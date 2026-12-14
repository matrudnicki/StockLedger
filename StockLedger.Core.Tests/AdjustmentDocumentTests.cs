namespace StockLedger.Core.Tests;

public class AdjustmentDocumentTests
{
    private static readonly DateOnly Today = new(2026, 12, 14);

    private static Quantity Kg(decimal value) => new(value, Unit.Kilogram);

    private static Product CreateProduct() =>
        new("SLOD", "Słód", Unit.Kilogram, 1m, new Money(4m));

    private static Location CreateLocation() =>
        new Warehouse("MAG1", "Główny").AddZone("A", "Suche").AddLocation("A-01", 1000m);

    [Fact]
    public void InternalIssue_Post_WritesOffFromLocation()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var location = CreateLocation();
        stock.Receive(product, location, Kg(10m), new Money(40m), Today);
        var document = new InternalIssueDocument(Today);
        document.AddLine(DocumentLine.ForWriteOff(product, Kg(3m), location));

        document.Post(stock);

        Assert.StartsWith("RW/", document.Number);
        Assert.Null(document.Contractor);
        Assert.Equal(new Money(12m), document.TotalCost);
        Assert.Equal(Kg(7m), stock.GetQuantity(product));
    }

    [Fact]
    public void InternalIssue_AddIssueLine_Throws()
    {
        var document = new InternalIssueDocument(Today);

        Assert.Throws<ArgumentException>(
            () => document.AddLine(DocumentLine.ForIssue(CreateProduct(), Kg(1m))));
    }

    [Fact]
    public void InternalReceipt_Post_AddsStockWithoutSupplier()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var document = new InternalReceiptDocument(Today);
        document.AddLine(DocumentLine.ForReceipt(product, Kg(5m), new Money(4m), CreateLocation()));

        document.Post(stock);

        Assert.StartsWith("PW/", document.Number);
        Assert.Equal(new Money(20m), document.TotalValue);
        Assert.Equal(Kg(5m), stock.GetQuantity(product));
    }

    [Fact]
    public void IssueDocument_AddWriteOffLine_Throws()
    {
        var customer = new Contractor("Sklep", ContractorType.Customer, "5260250995");
        var document = new IssueDocument(Today, customer);

        Assert.Throws<ArgumentException>(
            () => document.AddLine(DocumentLine.ForWriteOff(CreateProduct(), Kg(1m), CreateLocation())));
    }
}