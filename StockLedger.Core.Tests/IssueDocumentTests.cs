namespace StockLedger.Core.Tests;

public class IssueDocumentTests
{
    private static readonly DateOnly Today = new(2026, 12, 4);

    private static Quantity Kg(decimal value) => new(value, Unit.Kilogram);

    private static Product CreateProduct() =>
        new("SLOD", "Słód", Unit.Kilogram, 1m, new Money(4m));

    private static Contractor CreateCustomer() =>
        new("Sklep", ContractorType.Customer, "5260250995");

    private static Location CreateLocation() =>
        new Warehouse("MAG1", "Główny").AddZone("A", "Suche").AddLocation("A-01", 1000m);

    [Fact]
    public void Constructor_SupplierInsteadOfCustomer_Throws()
    {
        var supplier = new Contractor("Dostawca", ContractorType.Supplier, "1234563218");

        Assert.Throws<DomainException>(() => new IssueDocument(Today, supplier));
    }

    [Fact]
    public void AddLine_ReceiptLine_Throws()
    {
        var document = new IssueDocument(Today, CreateCustomer());
        var line = DocumentLine.ForReceipt(CreateProduct(), Kg(1m), new Money(4m), CreateLocation());

        Assert.Throws<ArgumentException>(() => document.AddLine(line));
    }

    [Fact]
    public void Post_IssuesStockAndStoresResults()
    {
        var stock = new Stock();
        var product = CreateProduct();
        stock.Receive(product, CreateLocation(), Kg(10m), new Money(40m), Today);
        var document = new IssueDocument(Today, CreateCustomer());
        document.AddLine(DocumentLine.ForIssue(product, Kg(4m)));

        document.Post(stock);

        var result = Assert.Single(document.Results);
        Assert.Equal(new Money(16m), result.TotalCost);
        Assert.Equal(new Money(16m), document.TotalCost);
        Assert.Equal(Kg(6m), stock.GetQuantity(product));
    }

    [Fact]
    public void Post_SecondLineFails_RestoresStockAndKeepsResultsEmpty()
    {
        var stock = new Stock();
        var product = CreateProduct();
        stock.Receive(product, CreateLocation(), Kg(10m), new Money(40m), Today);
        var document = new IssueDocument(Today, CreateCustomer());
        document.AddLine(DocumentLine.ForIssue(product, Kg(6m)));
        document.AddLine(DocumentLine.ForIssue(product, Kg(6m)));

        Assert.Throws<InsufficientStockException>(() => document.Post(stock));

        Assert.Equal(Kg(10m), stock.GetQuantity(product));
        Assert.Equal(new Money(40m), stock.GetValue(product));
        Assert.Empty(document.Results);
        Assert.Equal(DocumentStatus.Draft, document.Status);
    }

    [Fact]
    public void Post_WeightedAverageFails_RestoresOriginalLotValues()
    {
        var stock = new Stock();
        var product = new Product("CHMIEL", "Chmiel", Unit.Kilogram, 1m, new Money(10m),
            valuation: ValuationType.WeightedAverage);
        var location = CreateLocation();
        stock.Receive(product, location, Kg(10m), new Money(40m), Today.AddDays(-5));
        stock.Receive(product, location, Kg(10m), new Money(80m), Today);
        var document = new IssueDocument(Today, CreateCustomer());
        document.AddLine(DocumentLine.ForIssue(product, Kg(5m)));
        document.AddLine(DocumentLine.ForIssue(product, Kg(100m)));

        Assert.Throws<InsufficientStockException>(() => document.Post(stock));

        // Średnia ważona wyrównała wartości partii do 60 zł, ale migawka przywróciła 40 i 80 zł.
        Assert.Equal(new Money(40m), stock.Lots[0].RemainingValue);
        Assert.Equal(new Money(80m), stock.Lots[1].RemainingValue);
    }
}