namespace StockLedger.Core.Tests;

public class ReceiptDocumentTests
{
    private static readonly DateOnly Today = new(2026, 12, 4);

    private static Quantity Kg(decimal value) => new(value, Unit.Kilogram);

    private static Product CreateProduct() =>
        new("SLOD", "Słód", Unit.Kilogram, 1m, new Money(4m));

    private static Contractor CreateSupplier() =>
        new("Dostawca", ContractorType.Supplier, "1234563218");

    private static Location CreateLocation(decimal maxLoadKg = 1000m) =>
        new Warehouse("MAG1", "Główny").AddZone("A", "Suche").AddLocation("A-01", maxLoadKg);

    [Fact]
    public void Constructor_CustomerInsteadOfSupplier_Throws()
    {
        var customer = new Contractor("Sklep", ContractorType.Customer, "5260250995");

        Assert.Throws<DomainException>(() => new ReceiptDocument(Today, customer));
    }

    [Fact]
    public void AddLine_IssueLine_Throws()
    {
        var document = new ReceiptDocument(Today, CreateSupplier());

        Assert.Throws<ArgumentException>(
            () => document.AddLine(DocumentLine.ForIssue(CreateProduct(), Kg(1m))));
    }

    [Fact]
    public void AddLine_PerishableWithoutExpiryDate_Throws()
    {
        var document = new ReceiptDocument(Today, CreateSupplier());
        var milk = new Product("MLEKO", "Mleko", Unit.Kilogram, 1m, new Money(3m), tracksExpiry: true);

        Assert.Throws<DomainException>(
            () => document.AddLine(DocumentLine.ForReceipt(milk, Kg(1m), new Money(3m), CreateLocation())));
        Assert.Empty(document.Lines);
    }

    [Fact]
    public void Post_ReceivesAllLines()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var location = CreateLocation();
        var document = new ReceiptDocument(Today, CreateSupplier());
        document.AddLine(DocumentLine.ForReceipt(product, Kg(10m), new Money(4m), location));
        document.AddLine(DocumentLine.ForReceipt(product, Kg(5m), new Money(6m), location));

        document.Post(stock);

        Assert.Equal(2, stock.Lots.Count);
        Assert.Equal(Kg(15m), stock.GetQuantity(product));
        Assert.Equal(new Money(70m), stock.GetValue(product));
        Assert.Equal(new Money(70m), document.TotalValue);
    }

    [Fact]
    public void Post_SecondLineExceedsCapacity_ChangesNothing()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var location = CreateLocation(maxLoadKg: 10m);
        var document = new ReceiptDocument(Today, CreateSupplier());
        document.AddLine(DocumentLine.ForReceipt(product, Kg(6m), new Money(4m), location));
        document.AddLine(DocumentLine.ForReceipt(product, Kg(6m), new Money(4m), location));

        Assert.Throws<LocationCapacityException>(() => document.Post(stock));

        // Pierwsza linia też została cofnięta: wszystko albo nic.
        Assert.Empty(stock.Lots);
        Assert.Equal(DocumentStatus.Draft, document.Status);
        Assert.Null(document.Number);
    }
    [Fact]
    public void AddLine_InactiveProduct_Throws()
    {
        var document = new ReceiptDocument(Today, CreateSupplier());
        var product = CreateProduct();
        product.Deactivate();

        Assert.Throws<DomainException>(
            () => document.AddLine(DocumentLine.ForReceipt(product, Kg(1m), new Money(4m), CreateLocation())));
        Assert.Empty(document.Lines);
    }
}