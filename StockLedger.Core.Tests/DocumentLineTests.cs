namespace StockLedger.Core.Tests;

public class DocumentLineTests
{
    private static Product CreateProduct() =>
        new("SLOD", "Słód", Unit.Kilogram, 1m, new Money(4m));

    private static Quantity Kg(decimal value) => new(value, Unit.Kilogram);

    private static Zone CreateZone() => new Warehouse("MAG1", "Główny").AddZone("A", "Suche");

    [Fact]
    public void ForReceipt_StoresDataAndComputesValue()
    {
        var location = CreateZone().AddLocation("A-01", 1000m);
        var expiry = new DateOnly(2027, 1, 31);

        var line = DocumentLine.ForReceipt(CreateProduct(), Kg(10m), new Money(4m), location, expiry);

        Assert.Equal(Kg(10m), line.Quantity);
        Assert.Equal(new Money(4m), line.UnitPrice);
        Assert.Equal(new Money(40m), line.Value);
        Assert.Same(location, line.Location);
        Assert.Null(line.SourceLocation);
        Assert.Equal(expiry, line.ExpiryDate);
    }

    [Fact]
    public void ForReceipt_NullLocation_Throws()
    {
        Assert.Throws<ArgumentNullException>(
            () => DocumentLine.ForReceipt(CreateProduct(), Kg(1m), new Money(4m), null!));
    }

    [Fact]
    public void ForReceipt_NegativePrice_Throws()
    {
        var location = CreateZone().AddLocation("A-01", 1000m);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => DocumentLine.ForReceipt(CreateProduct(), Kg(1m), new Money(-1m), location));
    }

    [Fact]
    public void ForReceipt_WrongUnit_Throws()
    {
        var location = CreateZone().AddLocation("A-01", 1000m);

        Assert.Throws<UnitMismatchException>(
            () => DocumentLine.ForReceipt(CreateProduct(), new Quantity(1m, Unit.Piece), new Money(4m), location));
    }

    [Fact]
    public void ForIssue_HasNoLocationsAndZeroValue()
    {
        var line = DocumentLine.ForIssue(CreateProduct(), Kg(3m));

        Assert.Null(line.Location);
        Assert.Null(line.SourceLocation);
        Assert.Equal(Money.Zero, line.Value);
    }

    [Fact]
    public void ForIssue_ZeroQuantity_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => DocumentLine.ForIssue(CreateProduct(), Kg(0m)));
    }

    [Fact]
    public void ForTransfer_StoresSourceAndDestination()
    {
        var zone = CreateZone();
        var source = zone.AddLocation("A-01", 1000m);
        var destination = zone.AddLocation("A-02", 1000m);

        var line = DocumentLine.ForTransfer(CreateProduct(), Kg(5m), source, destination);

        Assert.Same(source, line.SourceLocation);
        Assert.Same(destination, line.Location);
    }

    [Fact]
    public void ForTransfer_SameLocation_Throws()
    {
        var location = CreateZone().AddLocation("A-01", 1000m);

        Assert.Throws<ArgumentException>(
            () => DocumentLine.ForTransfer(CreateProduct(), Kg(5m), location, location));
    }
}