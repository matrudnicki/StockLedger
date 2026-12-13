namespace StockLedger.Core.Tests;

public class ReportsTests
{
    private static readonly DateOnly Today = new(2026, 12, 13);

    private static Quantity Kg(decimal value) => new(value, Unit.Kilogram);

    private static WarehouseSystem CreateSystem()
    {
        var system = new WarehouseSystem();
        system.AddProduct(new Product("SLOD", "Słód", Unit.Kilogram, 1m, new Money(4m)));
        var zone = system.AddWarehouse("MAG1", "Główny").AddZone("A", "Suche");
        zone.AddLocation("A-01", 1000m);
        zone.AddLocation("A-02", 1000m);
        system.AddContractor(new Contractor("Dostawca", ContractorType.Supplier, "1234563218"));
        system.AddContractor(new Contractor("Sklep", ContractorType.Customer, "5260250995"));
        return system;
    }

    private static void PostReceipt(WarehouseSystem system, DateOnly date, decimal kg, decimal unitPrice)
    {
        var document = system.CreateReceipt(date, "1234563218");
        document.AddLine(DocumentLine.ForReceipt(
            system.GetProduct("SLOD"), Kg(kg), new Money(unitPrice), system.GetLocation("MAG1/A/A-01")));
        system.PostDocument(document.Id);
    }

    private static void PostIssue(WarehouseSystem system, DateOnly date, decimal kg)
    {
        var document = system.CreateIssue(date, "5260250995");
        document.AddLine(DocumentLine.ForIssue(system.GetProduct("SLOD"), Kg(kg)));
        system.PostDocument(document.Id);
    }

    [Fact]
    public void ProductHistory_ReceiptThenIssue_ShowsBalanceAfterEachMovement()
    {
        var system = CreateSystem();
        PostReceipt(system, Today, 10m, 4m);
        PostIssue(system, Today, 4m);

        var history = system.GetProductHistory("slod");

        Assert.Equal(2, history.Count);
        Assert.Equal(MovementType.Receipt, history[0].Type);
        Assert.Equal(new Money(40m), history[0].Value);
        Assert.Equal(Kg(10m), history[0].BalanceAfter);
        Assert.Equal("MAG1/A/A-01", history[0].To!.FullCode);
        Assert.StartsWith("PZ/", history[0].DocumentNumber);

        Assert.Equal(MovementType.Issue, history[1].Type);
        Assert.Equal(-4m, history[1].BalanceChange);
        Assert.Equal(new Money(16m), history[1].Value);
        Assert.Equal(Kg(6m), history[1].BalanceAfter);
        Assert.Equal("MAG1/A/A-01", history[1].From!.FullCode);
    }

    [Fact]
    public void ProductHistory_IssueFromTwoLots_HasMovementPerLot()
    {
        var system = CreateSystem();
        PostReceipt(system, Today.AddDays(-1), 5m, 2m);
        PostReceipt(system, Today, 5m, 4m);
        PostIssue(system, Today, 8m);

        var history = system.GetProductHistory("SLOD");

        // Dwa przyjęcia i dwa ruchy wydania: 5 kg ze starszej partii (10 zł) i 3 kg z nowszej (12 zł).
        Assert.Equal(4, history.Count);
        Assert.Equal(new Money(10m), history[2].Value);
        Assert.Equal(new Money(12m), history[3].Value);
        Assert.Equal(Kg(2m), history[3].BalanceAfter);
    }

    [Fact]
    public void ProductHistory_Transfer_DoesNotChangeBalance()
    {
        var system = CreateSystem();
        PostReceipt(system, Today, 10m, 4m);
        var transfer = system.CreateTransfer(Today);
        transfer.AddLine(DocumentLine.ForTransfer(system.GetProduct("SLOD"), Kg(4m),
            system.GetLocation("MAG1/A/A-01"), system.GetLocation("MAG1/A/A-02")));
        system.PostDocument(transfer.Id);

        var movement = system.GetProductHistory("SLOD")[1];

        Assert.Equal(MovementType.Transfer, movement.Type);
        Assert.Equal(0m, movement.BalanceChange);
        Assert.Equal(Kg(10m), movement.BalanceAfter);
        Assert.Equal("MAG1/A/A-01", movement.From!.FullCode);
        Assert.Equal("MAG1/A/A-02", movement.To!.FullCode);
    }

    [Fact]
    public void ProductHistory_IgnoresDraftAndCancelledDocuments()
    {
        var system = CreateSystem();
        PostReceipt(system, Today, 10m, 4m);
        var draft = system.CreateIssue(Today, "5260250995");
        draft.AddLine(DocumentLine.ForIssue(system.GetProduct("SLOD"), Kg(1m)));
        var cancelled = system.CreateIssue(Today, "5260250995");
        cancelled.AddLine(DocumentLine.ForIssue(system.GetProduct("SLOD"), Kg(1m)));
        cancelled.Cancel();

        Assert.Single(system.GetProductHistory("SLOD"));
    }

    [Fact]
    public void ProductHistory_ContainsOnlyRequestedProduct()
    {
        var system = CreateSystem();
        var hop = system.AddProduct(new Product("CHMIEL", "Chmiel", Unit.Kilogram, 1m, new Money(80m)));
        var location = system.GetLocation("MAG1/A/A-01");
        var document = system.CreateReceipt(Today, "1234563218");
        document.AddLine(DocumentLine.ForReceipt(system.GetProduct("SLOD"), Kg(10m), new Money(4m), location));
        document.AddLine(DocumentLine.ForReceipt(hop, Kg(2m), new Money(80m), location));
        system.PostDocument(document.Id);

        var history = system.GetProductHistory("SLOD");

        Assert.Equal(Kg(10m), Assert.Single(history).Quantity);
    }
}