namespace StockLedger.Core.Tests;

public class JsonWarehouseRepositoryTests
{
    private static readonly DateOnly Today = new(2026, 12, 14);

    private static Quantity Kg(decimal value) => new(value, Unit.Kilogram);

    private static string CreateTempPath() =>
        Path.Combine(Path.GetTempPath(), $"stockledger-{Guid.NewGuid()}.json");

    private static WarehouseSystem CreateSampleSystem()
    {
        var system = new WarehouseSystem();
        var malt = system.AddProduct(new Product("SLOD", "Słód", Unit.Kilogram, 1m, new Money(4m)));
        malt.Category = "Surowce";
        malt.MinStock = 5m;
        var hop = system.AddProduct(new Product("CHMIEL", "Chmiel", Unit.Kilogram, 1m, new Money(80m),
            valuation: ValuationType.WeightedAverage));

        var zone = system.AddWarehouse("MAG1", "Główny").AddZone("A", "Suche");
        zone.AddLocation("A-01", 1000m);
        zone.AddLocation("A-02", 500m);

        system.AddContractor(new Contractor("Dostawca", ContractorType.Supplier, "1234563218", "biuro@dostawca.pl"));
        system.AddContractor(new Contractor("Sklep", ContractorType.Customer, "5260250995"));

        var receipt = system.CreateReceipt(Today, "1234563218");
        receipt.AddLine(DocumentLine.ForReceipt(malt, Kg(10m), new Money(4m), system.GetLocation("MAG1/A/A-01")));
        receipt.AddLine(DocumentLine.ForReceipt(hop, Kg(4m), new Money(80m), system.GetLocation("MAG1/A/A-01")));
        system.PostDocument(receipt.Id);

        var issue = system.CreateIssue(Today, "5260250995");
        issue.AddLine(DocumentLine.ForIssue(malt, Kg(3m)));
        system.PostDocument(issue.Id);

        var draft = system.CreateTransfer(Today);
        draft.AddLine(DocumentLine.ForTransfer(malt, Kg(2m),
            system.GetLocation("MAG1/A/A-01"), system.GetLocation("MAG1/A/A-02")));

        system.CreateIssue(Today, "5260250995").Cancel();

        // Chmiel wycofany już po przyjęciu: odczyt musi to odtworzyć w dobrej kolejności.
        hop.Deactivate();

        return system;
    }

    private static WarehouseSystem SaveAndLoad(WarehouseSystem system)
    {
        var path = CreateTempPath();
        try
        {
            var repository = new JsonWarehouseRepository(path);
            repository.Save(system);
            return repository.Load()!;
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Load_MissingFile_ReturnsNull()
    {
        var repository = new JsonWarehouseRepository(CreateTempPath());

        Assert.Null(repository.Load());
    }

    [Fact]
    public void SaveThenLoad_RestoresCatalogStructureAndContractors()
    {
        var loaded = SaveAndLoad(CreateSampleSystem());

        var malt = loaded.GetProduct("SLOD");
        Assert.Equal("Surowce", malt.Category);
        Assert.Equal(5m, malt.MinStock);
        Assert.True(malt.IsActive);

        var hop = loaded.GetProduct("CHMIEL");
        Assert.False(hop.IsActive);
        Assert.Equal(ValuationType.WeightedAverage, hop.Valuation);

        Assert.Equal(500m, loaded.GetLocation("MAG1/A/A-02").MaxLoadKg);
        Assert.Equal("biuro@dostawca.pl", loaded.GetContractor("1234563218").Email);
    }

    [Fact]
    public void SaveThenLoad_RestoresDocumentsWithIdsNumbersAndStatuses()
    {
        var original = CreateSampleSystem();

        var loaded = SaveAndLoad(original);

        Assert.Equal(original.Documents.Count, loaded.Documents.Count);
        foreach (var document in original.Documents)
        {
            var restored = loaded.GetDocument(document.Id);
            Assert.Equal(document.Prefix, restored.Prefix);
            Assert.Equal(document.Status, restored.Status);
            Assert.Equal(document.Number, restored.Number);
            Assert.Equal(document.Lines.Count, restored.Lines.Count);
        }
    }

    [Fact]
    public void SaveThenLoad_RebuildsStockAndHistoryByPostingDocumentsAgain()
    {
        var original = CreateSampleSystem();

        var loaded = SaveAndLoad(original);

        Assert.Equal(Kg(7m), loaded.Stock.GetQuantity(loaded.GetProduct("SLOD")));
        Assert.Equal(new Money(28m), loaded.Stock.GetValue(loaded.GetProduct("SLOD")));
        Assert.Equal(new Money(320m), loaded.Stock.GetValue(loaded.GetProduct("CHMIEL")));
        Assert.Equal(original.Stock.GetTotalValue(), loaded.Stock.GetTotalValue());
        Assert.Equal(2, loaded.GetProductHistory("SLOD").Count);
    }

    [Fact]
    public void Save_WritesReadableJson()
    {
        var path = CreateTempPath();
        try
        {
            new JsonWarehouseRepository(path).Save(CreateSampleSystem());

            var json = File.ReadAllText(path);

            Assert.Contains("Słód", json);
            Assert.Contains("\"Kilogram\"", json);
            Assert.Contains("\"PostingOrder\"", json);
        }
        finally
        {
            File.Delete(path);
        }
    }
    [Fact]
    public void SaveThenLoad_RestoresStocktakesAndAdjustmentDocuments()
    {
        var system = CreateSampleSystem();

        var approved = system.StartStocktake(Today, "MAG1", "MAG1/A/A-01");
        for (var i = 0; i < approved.Lines.Count; i++)
        {
            var line = approved.Lines[i];
            var counted = line.Product.Sku == "SLOD" ? Kg(6m) : line.BookQuantity;
            approved.SetCountedQuantity(i, counted);
        }
        system.ApproveStocktake(approved.Id);

        var open = system.StartStocktake(Today, "MAG1", null);
        open.SetCountedQuantity(0, open.Lines[0].BookQuantity);

        var loaded = SaveAndLoad(system);

        var restoredApproved = loaded.GetStocktake(approved.Id);
        Assert.Equal(StocktakeStatus.Approved, restoredApproved.Status);
        Assert.Equal(approved.AdjustmentDocuments[0].Number,
            Assert.Single(restoredApproved.AdjustmentDocuments).Number);
        Assert.Equal(Kg(6m), loaded.Stock.GetQuantity(loaded.GetProduct("SLOD")));

        var restoredOpen = loaded.GetStocktake(open.Id);
        Assert.Equal(StocktakeStatus.Open, restoredOpen.Status);
        Assert.Equal(open.Lines.Count, restoredOpen.Lines.Count);
        Assert.True(restoredOpen.Lines[0].IsCounted);
        Assert.False(restoredOpen.Lines[1].IsCounted);
    }
}