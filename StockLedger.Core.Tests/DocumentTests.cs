namespace StockLedger.Core.Tests;

/// <summary>Wspólne zachowanie dokumentów (statusy, linie, numer), sprawdzane na przykładzie PZ</summary>
public class DocumentTests
{
    private static readonly DateOnly Today = new(2026, 12, 4);

    private static Product CreateProduct() =>
        new("SLOD", "Słód", Unit.Kilogram, 1m, new Money(4m));

    private static Contractor CreateSupplier() =>
        new("Dostawca", ContractorType.Supplier, "1234563218");

    private static Location CreateLocation() =>
        new Warehouse("MAG1", "Główny").AddZone("A", "Suche").AddLocation("A-01", 1000m);

    private static DocumentLine CreateLine() =>
        DocumentLine.ForReceipt(CreateProduct(), new Quantity(10m, Unit.Kilogram), new Money(4m), CreateLocation());

    private static ReceiptDocument CreateDraftWithLine(DateOnly date)
    {
        var document = new ReceiptDocument(date, CreateSupplier());
        document.AddLine(CreateLine());
        return document;
    }

    [Fact]
    public void NewDocument_IsDraftWithoutNumber()
    {
        var document = new ReceiptDocument(Today, CreateSupplier());

        Assert.Equal(DocumentStatus.Draft, document.Status);
        Assert.Null(document.Number);
        Assert.NotEqual(Guid.Empty, document.Id);
        Assert.Empty(document.Lines);
        Assert.Equal("PZ (roboczy)", document.ToString());
    }

    [Fact]
    public void Post_AssignsNumberAndPostedStatus()
    {
        // Rok 2081 nie występuje w żadnym innym teście PZ, więc numer jest przewidywalny.
        var document = CreateDraftWithLine(new DateOnly(2081, 3, 1));

        document.Post(new Stock());

        Assert.Equal(DocumentStatus.Posted, document.Status);
        Assert.Equal("PZ/2081/0001", document.Number);
    }

    [Fact]
    public void Post_Twice_Throws()
    {
        var document = CreateDraftWithLine(Today);
        var stock = new Stock();
        document.Post(stock);

        Assert.Throws<InvalidDocumentStateException>(() => document.Post(stock));
        Assert.Single(stock.Lots);
    }

    [Fact]
    public void Post_EmptyDocument_Throws()
    {
        var document = new ReceiptDocument(Today, CreateSupplier());

        Assert.Throws<InvalidDocumentStateException>(() => document.Post(new Stock()));
        Assert.Equal(DocumentStatus.Draft, document.Status);
    }

    [Fact]
    public void AddLine_AfterPost_Throws()
    {
        var document = CreateDraftWithLine(Today);
        document.Post(new Stock());

        Assert.Throws<InvalidDocumentStateException>(() => document.AddLine(CreateLine()));
        Assert.Single(document.Lines);
    }

    [Fact]
    public void RemoveLine_RemovesLineFromDraft()
    {
        var document = CreateDraftWithLine(Today);

        document.RemoveLine(0);

        Assert.Empty(document.Lines);
    }

    [Fact]
    public void RemoveLine_WrongIndex_Throws()
    {
        var document = CreateDraftWithLine(Today);

        Assert.Throws<ArgumentOutOfRangeException>(() => document.RemoveLine(1));
    }

    [Fact]
    public void Cancel_Draft_SetsCancelledAndBlocksPosting()
    {
        var document = CreateDraftWithLine(Today);
        var stock = new Stock();

        document.Cancel();

        Assert.Equal(DocumentStatus.Cancelled, document.Status);
        Assert.Throws<InvalidDocumentStateException>(() => document.Post(stock));
        Assert.Empty(stock.Lots);
    }

    [Fact]
    public void Cancel_PostedDocument_Throws()
    {
        var document = CreateDraftWithLine(Today);
        document.Post(new Stock());

        Assert.Throws<InvalidDocumentStateException>(() => document.Cancel());
        Assert.Equal(DocumentStatus.Posted, document.Status);
    }
}