namespace StockLedger.Core.Tests;

public class StocktakeTests
{
    private static readonly DateOnly Today = new(2026, 12, 14);

    private static Quantity Kg(decimal value) => new(value, Unit.Kilogram);

    /// <summary>Słód 10 kg (4 zł/kg) na półce A-01, mleko 20 kg (3 zł/kg) w chłodni A-02 o udźwigu 30 kg</summary>
    private static WarehouseSystem CreateSystem()
    {
        var system = new WarehouseSystem();
        var malt = system.AddProduct(new Product("SLOD", "Słód", Unit.Kilogram, 1m, new Money(4m)));
        var milk = system.AddProduct(new Product("MLEKO", "Mleko", Unit.Kilogram, 1m, new Money(3m), tracksExpiry: true));
        var zone = system.AddWarehouse("MAG1", "Główny").AddZone("A", "Suche");
        var shelf = zone.AddLocation("A-01", 1000m);
        var fridge = zone.AddLocation("A-02", 30m);
        system.AddContractor(new Contractor("Dostawca", ContractorType.Supplier, "1234563218"));
        system.AddContractor(new Contractor("Sklep", ContractorType.Customer, "5260250995"));

        var receipt = system.CreateReceipt(Today.AddDays(-5), "1234563218");
        receipt.AddLine(DocumentLine.ForReceipt(malt, Kg(10m), new Money(4m), shelf));
        receipt.AddLine(DocumentLine.ForReceipt(milk, Kg(20m), new Money(3m), fridge, Today.AddDays(10)));
        system.PostDocument(receipt.Id);

        return system;
    }

    private static int IndexOf(Stocktake stocktake, string sku)
    {
        for (var i = 0; i < stocktake.Lines.Count; i++)
        {
            if (stocktake.Lines[i].Product.Sku == sku)
            {
                return i;
            }
        }
        throw new InvalidOperationException($"Brak linii dla {sku}.");
    }

    [Fact]
    public void Start_WholeWarehouse_CreatesLinePerProductAndLocation()
    {
        var system = CreateSystem();

        var stocktake = system.StartStocktake(Today, "MAG1", null);

        Assert.Equal(StocktakeStatus.Open, stocktake.Status);
        Assert.Equal(2, stocktake.Lines.Count);
        var malt = stocktake.Lines[IndexOf(stocktake, "SLOD")];
        Assert.Equal(Kg(10m), malt.BookQuantity);
        Assert.Equal(new Money(4m), malt.UnitCost);
        Assert.Null(malt.CountedQuantity);
        Assert.Null(malt.Difference);
    }

    [Fact]
    public void Start_SingleLocation_CoversOnlyThatLocation()
    {
        var system = CreateSystem();

        var stocktake = system.StartStocktake(Today, "MAG1", "MAG1/A/A-02");

        Assert.Equal("MLEKO", Assert.Single(stocktake.Lines).Product.Sku);
    }

    [Fact]
    public void Start_LocationFromOtherWarehouse_Throws()
    {
        var system = CreateSystem();
        system.AddWarehouse("MAG2", "Drugi").AddZone("B", "Plac").AddLocation("B-01", 100m);

        Assert.Throws<ArgumentException>(() => system.StartStocktake(Today, "MAG1", "MAG2/B/B-01"));
    }

    [Fact]
    public void Approve_NotEverythingCounted_Throws()
    {
        var system = CreateSystem();
        var stocktake = system.StartStocktake(Today, "MAG1", null);
        stocktake.SetCountedQuantity(IndexOf(stocktake, "SLOD"), Kg(10m));

        Assert.Throws<DomainException>(() => system.ApproveStocktake(stocktake.Id));
        Assert.Equal(StocktakeStatus.Open, stocktake.Status);
    }

    [Fact]
    public void Approve_ShortageAndSurplus_PostsRwAndPw()
    {
        var system = CreateSystem();
        var malt = system.GetProduct("SLOD");
        var milk = system.GetProduct("MLEKO");
        var stocktake = system.StartStocktake(Today, "MAG1", null);
        stocktake.SetCountedQuantity(IndexOf(stocktake, "SLOD"), Kg(7m));
        stocktake.SetCountedQuantity(IndexOf(stocktake, "MLEKO"), Kg(25m));

        system.ApproveStocktake(stocktake.Id);

        Assert.Equal(StocktakeStatus.Approved, stocktake.Status);
        Assert.Equal(2, stocktake.AdjustmentDocuments.Count);
        Assert.Equal("RW", stocktake.AdjustmentDocuments[0].Prefix);
        Assert.Equal("PW", stocktake.AdjustmentDocuments[1].Prefix);
        Assert.Equal(DocumentStatus.Posted, stocktake.AdjustmentDocuments[0].Status);
        Assert.Equal(Kg(7m), system.Stock.GetQuantity(malt));
        Assert.Equal(Kg(25m), system.Stock.GetQuantity(milk));
        // Nadwyżka 5 kg po koszcie z chwili rozpoczęcia (3 zł/kg): 60 + 15 zł.
        Assert.Equal(new Money(75m), system.Stock.GetValue(milk));
        // RW widać w kartotece jako ostatni ruch słodu.
        Assert.Equal(MovementType.Issue, system.GetProductHistory("SLOD")[1].Type);
    }

    [Fact]
    public void Approve_NoDifferences_CreatesNoDocuments()
    {
        var system = CreateSystem();
        var stocktake = system.StartStocktake(Today, "MAG1", null);
        stocktake.SetCountedQuantity(IndexOf(stocktake, "SLOD"), Kg(10m));
        stocktake.SetCountedQuantity(IndexOf(stocktake, "MLEKO"), Kg(20m));

        system.ApproveStocktake(stocktake.Id);

        Assert.Equal(StocktakeStatus.Approved, stocktake.Status);
        Assert.Empty(stocktake.AdjustmentDocuments);
        Assert.Single(system.Documents);
    }

    [Fact]
    public void Approve_StockChangedSinceStart_Throws()
    {
        var system = CreateSystem();
        var stocktake = system.StartStocktake(Today, "MAG1", null);
        stocktake.SetCountedQuantity(IndexOf(stocktake, "SLOD"), Kg(10m));
        stocktake.SetCountedQuantity(IndexOf(stocktake, "MLEKO"), Kg(20m));
        var issue = system.CreateIssue(Today, "5260250995");
        issue.AddLine(DocumentLine.ForIssue(system.GetProduct("SLOD"), Kg(1m)));
        system.PostDocument(issue.Id);

        Assert.Throws<DomainException>(() => system.ApproveStocktake(stocktake.Id));
    }

    [Fact]
    public void Approve_ShortageRemovesExpiredLotFirst()
    {
        var system = CreateSystem();
        var milk = system.GetProduct("MLEKO");
        var old = system.CreateReceipt(Today.AddDays(-10), "1234563218");
        old.AddLine(DocumentLine.ForReceipt(milk, Kg(5m), new Money(3m), system.GetLocation("MAG1/A/A-02"), Today.AddDays(-1)));
        system.PostDocument(old.Id);
        var stocktake = system.StartStocktake(Today, "MAG1", "MAG1/A/A-02");
        stocktake.SetCountedQuantity(0, Kg(20m));

        system.ApproveStocktake(stocktake.Id);

        // Policzono 20 z 25 kg: RW zdjął właśnie przeterminowane 5 kg.
        Assert.Equal(Kg(20m), system.Stock.GetQuantity(milk));
        Assert.DoesNotContain(system.Stock.Lots, lot => lot.IsExpiredOn(Today));
    }

    [Fact]
    public void Approve_SurplusExceedingCapacity_ThrowsAndChangesNothing()
    {
        var system = CreateSystem();
        var stocktake = system.StartStocktake(Today, "MAG1", null);
        stocktake.SetCountedQuantity(IndexOf(stocktake, "SLOD"), Kg(10m));
        stocktake.SetCountedQuantity(IndexOf(stocktake, "MLEKO"), Kg(40m));

        Assert.Throws<LocationCapacityException>(() => system.ApproveStocktake(stocktake.Id));
        Assert.Equal(StocktakeStatus.Open, stocktake.Status);
        Assert.Equal(Kg(20m), system.Stock.GetQuantity(system.GetProduct("MLEKO")));
    }

    [Fact]
    public void SetCountedQuantity_AfterApproval_Throws()
    {
        var system = CreateSystem();
        var stocktake = system.StartStocktake(Today, "MAG1", "MAG1/A/A-01");
        stocktake.SetCountedQuantity(0, Kg(10m));
        system.ApproveStocktake(stocktake.Id);

        Assert.Throws<InvalidDocumentStateException>(() => stocktake.SetCountedQuantity(0, Kg(9m)));
    }

    [Fact]
    public void Cancel_ThenApprove_Throws()
    {
        var system = CreateSystem();
        var stocktake = system.StartStocktake(Today, "MAG1", "MAG1/A/A-01");
        stocktake.SetCountedQuantity(0, Kg(8m));

        stocktake.Cancel();

        Assert.Throws<InvalidDocumentStateException>(() => system.ApproveStocktake(stocktake.Id));
        Assert.Equal(Kg(10m), system.Stock.GetQuantity(system.GetProduct("SLOD")));
    }
}