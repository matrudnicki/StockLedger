namespace StockLedger.Core.Tests;

public class TransferDocumentTests
{
    private static readonly DateOnly Today = new(2026, 12, 4);

    private static Quantity Kg(decimal value) => new(value, Unit.Kilogram);

    private static Product CreateProduct() =>
        new("SLOD", "Słód", Unit.Kilogram, 1m, new Money(4m));

    private static Zone CreateZone() => new Warehouse("MAG1", "Główny").AddZone("A", "Suche");

    [Fact]
    public void NewTransfer_HasNoContractor()
    {
        var document = new TransferDocument(Today);

        Assert.Null(document.Contractor);
        Assert.Equal("MM", document.Prefix);
    }

    [Fact]
    public void AddLine_IssueLine_Throws()
    {
        var document = new TransferDocument(Today);

        Assert.Throws<ArgumentException>(
            () => document.AddLine(DocumentLine.ForIssue(CreateProduct(), Kg(1m))));
    }

    [Fact]
    public void Post_MovesStockBetweenLocations()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var zone = CreateZone();
        var first = zone.AddLocation("A-01", 1000m);
        var second = zone.AddLocation("A-02", 1000m);
        stock.Receive(product, first, Kg(10m), new Money(40m), Today);
        var document = new TransferDocument(Today);
        document.AddLine(DocumentLine.ForTransfer(product, Kg(4m), first, second));

        document.Post(stock);

        Assert.Equal(6m, stock.GetLoadKg(first));
        Assert.Equal(4m, stock.GetLoadKg(second));
        Assert.Equal(new Money(40m), stock.GetValue(product));
    }

    [Fact]
    public void Post_SecondLineFails_RestoresStock()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var zone = CreateZone();
        var first = zone.AddLocation("A-01", 1000m);
        var second = zone.AddLocation("A-02", 1000m);
        stock.Receive(product, first, Kg(10m), new Money(40m), Today);
        var document = new TransferDocument(Today);
        document.AddLine(DocumentLine.ForTransfer(product, Kg(6m), first, second));
        document.AddLine(DocumentLine.ForTransfer(product, Kg(6m), first, second));

        Assert.Throws<InsufficientStockException>(() => document.Post(stock));

        var lot = Assert.Single(stock.Lots);
        Assert.Same(first, lot.Location);
        Assert.Equal(Kg(10m), lot.RemainingQuantity);
        Assert.Equal(new Money(40m), lot.RemainingValue);
        Assert.Equal(DocumentStatus.Draft, document.Status);
    }
}