using Xunit;

namespace StockLedger.Core.Tests;

public class StockTests
{
    private static readonly DateOnly Today = new(2026, 10, 29);

    private static Quantity Kg(decimal value) => new(value, Unit.Kilogram);

    private static Product CreateProduct(string sku = "SLOD", decimal unitWeightKg = 1m) =>
        new(sku, "Towar " + sku, Unit.Kilogram, unitWeightKg, new Money(4m));

    private static Location CreateLocation(decimal maxLoadKg = 1000m) =>
        new Warehouse("MAG1", "Główny").AddZone("A", "Suche").AddLocation("A-01", maxLoadKg);
    private static Zone CreateZone() => new Warehouse("MAG1", "Główny").AddZone("A", "Suche");

    [Fact]
    public void Receive_AddsLotToStock()
    {
        var stock = new Stock();

        var lot = stock.Receive(CreateProduct(), CreateLocation(), Kg(10m), new Money(40m), Today);

        Assert.Same(lot, Assert.Single(stock.Lots));
        Assert.Equal(Kg(10m), lot.RemainingQuantity);
        Assert.Equal(new Money(40m), lot.RemainingValue);
    }

    [Fact]
    public void Receive_UpToExactCapacity_IsAllowed()
    {
        var stock = new Stock();
        var location = CreateLocation(maxLoadKg: 100m);

        stock.Receive(CreateProduct(), location, Kg(60m), new Money(1m), Today);
        stock.Receive(CreateProduct(), location, Kg(40m), new Money(1m), Today);

        Assert.Equal(100m, stock.GetLoadKg(location));
    }

    [Fact]
    public void Receive_ExceedingCapacity_ThrowsAndAddsNothing()
    {
        var stock = new Stock();
        var location = CreateLocation(maxLoadKg: 100m);
        stock.Receive(CreateProduct(), location, Kg(60m), new Money(1m), Today);

        var exception = Assert.Throws<LocationCapacityException>(
            () => stock.Receive(CreateProduct(), location, Kg(50m), new Money(1m), Today));

        Assert.Same(location, exception.Location);
        Assert.Equal(60m, exception.CurrentLoadKg);
        Assert.Equal(50m, exception.AdditionalLoadKg);
        Assert.Single(stock.Lots);
    }

    [Fact]
    public void Receive_UsesUnitWeightOfProduct()
    {
        var stock = new Stock();
        var location = CreateLocation(maxLoadKg: 100m);
        var heavy = CreateProduct(unitWeightKg: 2m);

        stock.Receive(heavy, location, Kg(50m), new Money(1m), Today);

        Assert.Throws<LocationCapacityException>(
            () => stock.Receive(heavy, location, Kg(1m), new Money(1m), Today));
    }

    [Fact]
    public void Receive_InvalidLot_DoesNotChangeStock()
    {
        var stock = new Stock();

        Assert.Throws<UnitMismatchException>(
            () => stock.Receive(CreateProduct(), CreateLocation(), new Quantity(1m, Unit.Piece), new Money(1m), Today));

        Assert.Empty(stock.Lots);
    }

    [Fact]
    public void GetQuantity_SumsLotsOfTheProductOnly()
    {
        var stock = new Stock();
        var location = CreateLocation();
        var malt = CreateProduct("SLOD");
        var hops = CreateProduct("CHMIEL");
        stock.Receive(malt, location, Kg(5m), new Money(20m), Today);
        stock.Receive(malt, location, Kg(7m), new Money(30m), Today);
        stock.Receive(hops, location, Kg(3m), new Money(9m), Today);

        Assert.Equal(Kg(12m), stock.GetQuantity(malt));
    }

    [Fact]
    public void GetQuantity_ProductWithoutLots_IsZeroInProductUnit()
    {
        var stock = new Stock();

        Assert.Equal(Kg(0m), stock.GetQuantity(CreateProduct()));
    }

    [Fact]
    public void GetValue_SumsLotValuesOfTheProductOnly()
    {
        var stock = new Stock();
        var location = CreateLocation();
        var malt = CreateProduct("SLOD");
        var hops = CreateProduct("CHMIEL");
        stock.Receive(malt, location, Kg(5m), new Money(20m), Today);
        stock.Receive(malt, location, Kg(7m), new Money(30.50m), Today);
        stock.Receive(hops, location, Kg(3m), new Money(9m), Today);

        Assert.Equal(new Money(50.50m), stock.GetValue(malt));
    }

    [Fact]
    public void GetLoadKg_CountsOnlyGivenLocation()
    {
        var stock = new Stock();
        var zone = new Warehouse("MAG1", "Główny").AddZone("A", "Suche");
        var first = zone.AddLocation("A-01", 100m);
        var second = zone.AddLocation("A-02", 100m);
        stock.Receive(CreateProduct(), first, Kg(10m), new Money(1m), Today);
        stock.Receive(CreateProduct(), second, Kg(20m), new Money(1m), Today);

        Assert.Equal(10m, stock.GetLoadKg(first));
        Assert.Equal(20m, stock.GetLoadKg(second));
    }

    [Fact]
    public void LocationCapacityException_IsDomainException()
    {
        var exception = new LocationCapacityException(CreateLocation(), 1m, 2m);

        Assert.IsAssignableFrom<DomainException>(exception);
    }
    private static Product CreatePerishable() =>
    new("MLEKO", "Mleko", Unit.Kilogram, 1m, new Money(4m), tracksExpiry: true);

    [Fact]
    public void Issue_TakesFromOldestLotFirst()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var location = CreateLocation();
        var newer = stock.Receive(product, location, Kg(10m), new Money(60m), Today.AddDays(-1));
        var older = stock.Receive(product, location, Kg(10m), new Money(40m), Today.AddDays(-3));

        var result = stock.Issue(product, Kg(5m), Today);

        var part = Assert.Single(result.Parts);
        Assert.Same(older, part.Lot);
        Assert.Equal(new Money(20m), result.TotalCost);
        Assert.Equal(Kg(5m), older.RemainingQuantity);
        Assert.Equal(Kg(10m), newer.RemainingQuantity);
    }

    [Fact]
    public void Issue_SpansMultipleLots()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var location = CreateLocation();
        stock.Receive(product, location, Kg(10m), new Money(40m), Today.AddDays(-2));
        var second = stock.Receive(product, location, Kg(10m), new Money(60m), Today.AddDays(-1));

        var result = stock.Issue(product, Kg(15m), Today);

        Assert.Equal(2, result.Parts.Count);
        Assert.Equal(new Money(40m), result.Parts[0].Cost);
        Assert.Equal(new Money(30m), result.Parts[1].Cost);
        Assert.Equal(new Money(70m), result.TotalCost);
        Assert.Equal(Kg(15m), result.TotalQuantity);
        Assert.Equal(new Money(30m), second.RemainingValue);
    }

    [Fact]
    public void Issue_RemovesEmptyLots()
    {
        var stock = new Stock();
        var product = CreateProduct();
        stock.Receive(product, CreateLocation(), Kg(10m), new Money(40m), Today);

        stock.Issue(product, Kg(10m), Today);

        Assert.Empty(stock.Lots);
    }

    [Fact]
    public void Issue_MoreThanAvailable_ThrowsAndChangesNothing()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var lot = stock.Receive(product, CreateLocation(), Kg(10m), new Money(40m), Today);

        Assert.Throws<InsufficientStockException>(() => stock.Issue(product, Kg(15m), Today));

        Assert.Equal(Kg(10m), lot.RemainingQuantity);
        Assert.Equal(Kg(10m), stock.GetQuantity(product));
    }

    [Fact]
    public void Issue_NonPositiveQuantity_Throws()
    {
        var stock = new Stock();
        var product = CreateProduct();
        stock.Receive(product, CreateLocation(), Kg(10m), new Money(40m), Today);

        Assert.Throws<ArgumentOutOfRangeException>(() => stock.Issue(product, Kg(0m), Today));
    }

    [Fact]
    public void Issue_ProductWithExpiry_TakesEarliestExpiryFirst()
    {
        var stock = new Stock();
        var milk = CreatePerishable();
        var location = CreateLocation();
        // Starsze przyjęcie, ale dłuższy termin: FEFO ma wybrać drugą partię.
        stock.Receive(milk, location, Kg(10m), new Money(40m), Today.AddDays(-5), Today.AddDays(20));
        var shorter = stock.Receive(milk, location, Kg(10m), new Money(40m), Today.AddDays(-1), Today.AddDays(3));

        var result = stock.Issue(milk, Kg(5m), Today);

        var part = Assert.Single(result.Parts);
        Assert.Same(shorter, part.Lot);
    }

    [Fact]
    public void Issue_SkipsExpiredLots()
    {
        var stock = new Stock();
        var milk = CreatePerishable();
        var location = CreateLocation();
        stock.Receive(milk, location, Kg(10m), new Money(40m), Today.AddDays(-10), Today.AddDays(-1));
        var fresh = stock.Receive(milk, location, Kg(10m), new Money(40m), Today.AddDays(-1), Today.AddDays(10));

        var result = stock.Issue(milk, Kg(5m), Today);

        var part = Assert.Single(result.Parts);
        Assert.Same(fresh, part.Lot);
    }

    [Fact]
    public void Issue_ExpiredStockDoesNotCountAsAvailable()
    {
        var stock = new Stock();
        var milk = CreatePerishable();
        stock.Receive(milk, CreateLocation(), Kg(10m), new Money(40m), Today.AddDays(-10), Today.AddDays(-1));

        Assert.Throws<InsufficientStockException>(() => stock.Issue(milk, Kg(1m), Today));
    }
    private static Product CreateAveraged() =>
    new("MALT", "Słód", Unit.Kilogram, 1m, new Money(4m), valuation: ValuationType.WeightedAverage);

    [Fact]
    public void Issue_WeightedAverage_UsesAverageCost()
    {
        var stock = new Stock();
        var malt = CreateAveraged();
        var location = CreateLocation();
        stock.Receive(malt, location, Kg(10m), new Money(40m), Today.AddDays(-2));   // 4 zł/kg
        stock.Receive(malt, location, Kg(10m), new Money(60m), Today.AddDays(-1));   // 6 zł/kg

        var result = stock.Issue(malt, Kg(5m), Today);

        // Średnia to 5 zł/kg, więc 5 kg kosztuje 25 zł (FIFO dałoby 20 zł).
        Assert.Equal(new Money(25m), result.TotalCost);
    }

    [Fact]
    public void Issue_WeightedAverage_KeepsTotalValueConsistent()
    {
        var stock = new Stock();
        var malt = CreateAveraged();
        var location = CreateLocation();
        stock.Receive(malt, location, Kg(10m), new Money(40m), Today.AddDays(-2));
        stock.Receive(malt, location, Kg(10m), new Money(60m), Today.AddDays(-1));

        stock.Issue(malt, Kg(5m), Today);

        Assert.Equal(Kg(15m), stock.GetQuantity(malt));
        Assert.Equal(new Money(75m), stock.GetValue(malt));   // 100 zł - 25 zł
    }

    [Fact]
    public void Issue_WeightedAverage_IssuingEverythingCostsExactlyTotalValue()
    {
        var stock = new Stock();
        var malt = CreateAveraged();
        var location = CreateLocation();
        stock.Receive(malt, location, Kg(3m), new Money(10.00m), Today.AddDays(-3));
        stock.Receive(malt, location, Kg(3m), new Money(10.00m), Today.AddDays(-2));
        stock.Receive(malt, location, Kg(3m), new Money(10.01m), Today.AddDays(-1));

        var result = stock.Issue(malt, Kg(9m), Today);

        Assert.Equal(new Money(30.01m), result.TotalCost);   // ani grosza w tę ani w tamtą
        Assert.Empty(stock.Lots);
    }

    [Fact]
    public void Issue_Fifo_KeepsLotCosts()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var location = CreateLocation();
        var older = stock.Receive(product, location, Kg(10m), new Money(40m), Today.AddDays(-2));
        var newer = stock.Receive(product, location, Kg(10m), new Money(60m), Today.AddDays(-1));

        stock.Issue(product, Kg(5m), Today);

        Assert.Equal(new Money(20m), older.RemainingValue);
        Assert.Equal(new Money(60m), newer.RemainingValue);
    }

    [Fact]
    public void ValuationMethods_For_ReturnsMethodOfRequestedType()
    {
        Assert.Equal(ValuationType.Fifo, ValuationMethods.For(ValuationType.Fifo).Type);
        Assert.Equal(ValuationType.WeightedAverage, ValuationMethods.For(ValuationType.WeightedAverage).Type);
    }

    [Fact]
    public void ValuationMethods_For_UnknownType_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ValuationMethods.For((ValuationType)99));
    }
    [Fact]
    public void Transfer_MovesQuantityBetweenLocations_KeepsTotals()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var zone = CreateZone();
        var first = zone.AddLocation("A-01", 1000m);
        var second = zone.AddLocation("A-02", 1000m);
        stock.Receive(product, first, Kg(10m), new Money(40m), Today);

        stock.Transfer(product, Kg(4m), first, second, Today);

        Assert.Equal(Kg(10m), stock.GetQuantity(product));
        Assert.Equal(new Money(40m), stock.GetValue(product));
        Assert.Equal(6m, stock.GetLoadKg(first));
        Assert.Equal(4m, stock.GetLoadKg(second));
    }

    [Fact]
    public void Transfer_WholeLot_RemovesEmptySourceLot()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var zone = CreateZone();
        var first = zone.AddLocation("A-01", 1000m);
        var second = zone.AddLocation("A-02", 1000m);
        stock.Receive(product, first, Kg(10m), new Money(40m), Today);

        stock.Transfer(product, Kg(10m), first, second, Today);

        var lot = Assert.Single(stock.Lots);
        Assert.Same(second, lot.Location);
        Assert.Equal(new Money(40m), lot.RemainingValue);
    }

    [Fact]
    public void Transfer_KeepsReceivedDateAndExpiryDate()
    {
        var stock = new Stock();
        var product = new Product("MLEKO", "Mleko", Unit.Kilogram, 1m, new Money(4m), tracksExpiry: true);
        var zone = CreateZone();
        var first = zone.AddLocation("A-01", 1000m);
        var second = zone.AddLocation("A-02", 1000m);
        stock.Receive(product, first, Kg(10m), new Money(40m), Today.AddDays(-3), Today.AddDays(5));

        stock.Transfer(product, Kg(10m), first, second, Today);

        var lot = Assert.Single(stock.Lots);
        Assert.Equal(Today.AddDays(-3), lot.ReceivedOn);
        Assert.Equal(Today.AddDays(5), lot.ExpiryDate);
    }

    [Fact]
    public void Transfer_TakesOldestLotFirst_AndCarriesItsCost()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var zone = CreateZone();
        var first = zone.AddLocation("A-01", 1000m);
        var second = zone.AddLocation("A-02", 1000m);
        stock.Receive(product, first, Kg(5m), new Money(10m), Today.AddDays(-10));
        stock.Receive(product, first, Kg(5m), new Money(30m), Today);

        stock.Transfer(product, Kg(5m), first, second, Today);

        var moved = stock.Lots.Single(lot => lot.Location == second);
        var left = stock.Lots.Single(lot => lot.Location == first);
        Assert.Equal(new Money(10m), moved.RemainingValue);
        Assert.Equal(new Money(30m), left.RemainingValue);
    }

    [Fact]
    public void Transfer_WeightedAverage_KeepsTotalValueAndMovesAverageCost()
    {
        var stock = new Stock();
        var product = new Product("SLOD", "Słód", Unit.Kilogram, 1m, new Money(4m),
            valuation: ValuationType.WeightedAverage);
        var zone = CreateZone();
        var first = zone.AddLocation("A-01", 1000m);
        var second = zone.AddLocation("A-02", 1000m);
        stock.Receive(product, first, Kg(10m), new Money(40m), Today.AddDays(-5));
        stock.Receive(product, first, Kg(10m), new Money(80m), Today);

        stock.Transfer(product, Kg(10m), first, second, Today);

        var moved = stock.Lots.Single(lot => lot.Location == second);
        Assert.Equal(new Money(60m), moved.RemainingValue);
        Assert.Equal(new Money(120m), stock.GetValue(product));
    }

    [Fact]
    public void Transfer_OnlyUsesLotsFromSourceLocation()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var zone = CreateZone();
        var first = zone.AddLocation("A-01", 1000m);
        var second = zone.AddLocation("A-02", 1000m);
        stock.Receive(product, first, Kg(5m), new Money(10m), Today);
        stock.Receive(product, second, Kg(5m), new Money(10m), Today);

        // Łącznie jest 10 kg, ale w lokalizacji źródłowej tylko 5.
        Assert.Throws<InsufficientStockException>(
            () => stock.Transfer(product, Kg(6m), first, second, Today));
    }

    [Fact]
    public void Transfer_InsufficientStock_ThrowsAndChangesNothing()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var zone = CreateZone();
        var first = zone.AddLocation("A-01", 1000m);
        var second = zone.AddLocation("A-02", 1000m);
        stock.Receive(product, first, Kg(10m), new Money(40m), Today);

        Assert.Throws<InsufficientStockException>(
            () => stock.Transfer(product, Kg(11m), first, second, Today));

        var lot = Assert.Single(stock.Lots);
        Assert.Same(first, lot.Location);
        Assert.Equal(Kg(10m), lot.RemainingQuantity);
    }

    [Fact]
    public void Transfer_ExceedingDestinationCapacity_ThrowsAndChangesNothing()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var zone = CreateZone();
        var first = zone.AddLocation("A-01", 1000m);
        var second = zone.AddLocation("A-02", 5m);
        stock.Receive(product, first, Kg(10m), new Money(40m), Today);

        Assert.Throws<LocationCapacityException>(
            () => stock.Transfer(product, Kg(6m), first, second, Today));

        var lot = Assert.Single(stock.Lots);
        Assert.Same(first, lot.Location);
        Assert.Equal(Kg(10m), lot.RemainingQuantity);
    }

    [Fact]
    public void Transfer_SameLocation_Throws()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var location = CreateLocation();
        stock.Receive(product, location, Kg(10m), new Money(40m), Today);

        Assert.Throws<ArgumentException>(
            () => stock.Transfer(product, Kg(1m), location, location, Today));
    }

    [Fact]
    public void Transfer_ZeroQuantity_Throws()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var zone = CreateZone();
        var first = zone.AddLocation("A-01", 1000m);
        var second = zone.AddLocation("A-02", 1000m);
        stock.Receive(product, first, Kg(10m), new Money(40m), Today);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => stock.Transfer(product, Kg(0m), first, second, Today));
    }
    [Fact]
    public void Restore_UndoesIssueAndBringsBackRemovedLots()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var location = CreateLocation();
        stock.Receive(product, location, Kg(10m), new Money(40m), Today.AddDays(-1));
        stock.Receive(product, location, Kg(10m), new Money(60m), Today);
        var snapshot = stock.CreateSnapshot();

        // Pierwsza partia znika w całości, z drugiej schodzą 2 kg.
        stock.Issue(product, Kg(12m), Today);
        stock.Restore(snapshot);

        Assert.Equal(2, stock.Lots.Count);
        Assert.Equal(Kg(20m), stock.GetQuantity(product));
        Assert.Equal(new Money(100m), stock.GetValue(product));
    }

    [Fact]
    public void Restore_RemovesLotsAddedAfterSnapshot()
    {
        var stock = new Stock();
        var snapshot = stock.CreateSnapshot();

        stock.Receive(CreateProduct(), CreateLocation(), Kg(10m), new Money(40m), Today);
        stock.Restore(snapshot);

        Assert.Empty(stock.Lots);
    }
    [Fact]
    public void GetOccupancyPercent_ReturnsLoadAsPercentOfCapacity()
    {
        var stock = new Stock();
        var location = CreateLocation(maxLoadKg: 200m);

        Assert.Equal(0m, stock.GetOccupancyPercent(location));

        stock.Receive(CreateProduct(), location, Kg(50m), new Money(10m), Today);

        Assert.Equal(25m, stock.GetOccupancyPercent(location));
    }

    [Fact]
    public void GetOccupancyPercent_RoundsToOneDecimal()
    {
        var stock = new Stock();
        var location = CreateLocation(maxLoadKg: 300m);
        stock.Receive(CreateProduct(), location, Kg(100m), new Money(10m), Today);

        Assert.Equal(33.3m, stock.GetOccupancyPercent(location));
    }

    [Fact]
    public void GetTotalValue_SumsAllLots()
    {
        var stock = new Stock();
        var zone = CreateZone();
        stock.Receive(CreateProduct("SLOD"), zone.AddLocation("A-01", 1000m), Kg(10m), new Money(40m), Today);
        stock.Receive(CreateProduct("CHMIEL"), zone.AddLocation("A-02", 1000m), Kg(5m), new Money(60m), Today);

        Assert.Equal(new Money(100m), stock.GetTotalValue());
    }

    [Fact]
    public void GetExpiringLots_ReturnsLotsInWindowIncludingExpired_SortedByExpiry()
    {
        var stock = new Stock();
        var milk = new Product("MLEKO", "Mleko", Unit.Kilogram, 1m, new Money(3m), tracksExpiry: true);
        var location = CreateLocation();
        var expired = stock.Receive(milk, location, Kg(1m), new Money(3m), Today.AddDays(-10), Today.AddDays(-1));
        var soon = stock.Receive(milk, location, Kg(1m), new Money(3m), Today, Today.AddDays(3));
        stock.Receive(milk, location, Kg(1m), new Money(3m), Today, Today.AddDays(30));
        stock.Receive(CreateProduct(), location, Kg(1m), new Money(3m), Today);

        var result = stock.GetExpiringLots(Today, 7);

        Assert.Equal(2, result.Count);
        Assert.Same(expired, result[0]);
        Assert.Same(soon, result[1]);
    }

    [Fact]
    public void GetExpiringLots_NegativeDays_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Stock().GetExpiringLots(Today, -1));
    }

    [Fact]
    public void DaysToExpiry_CountsDaysAndIsNullWithoutExpiry()
    {
        var stock = new Stock();
        var milk = new Product("MLEKO", "Mleko", Unit.Kilogram, 1m, new Money(3m), tracksExpiry: true);
        var location = CreateLocation();
        var lot = stock.Receive(milk, location, Kg(1m), new Money(3m), Today, Today.AddDays(5));
        var plain = stock.Receive(CreateProduct(), location, Kg(1m), new Money(3m), Today);

        Assert.Equal(5, lot.DaysToExpiry(Today));
        Assert.Equal(-2, lot.DaysToExpiry(Today.AddDays(7)));
        Assert.Null(plain.DaysToExpiry(Today));
    }
    [Fact]
    public void GetQuantityAt_CountsOnlyGivenLocation()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var zone = CreateZone();
        var first = zone.AddLocation("A-01", 1000m);
        var second = zone.AddLocation("A-02", 1000m);
        stock.Receive(product, first, Kg(10m), new Money(40m), Today);
        stock.Receive(product, second, Kg(5m), new Money(30m), Today);

        Assert.Equal(Kg(10m), stock.GetQuantityAt(product, first));
        Assert.Equal(new Money(30m), stock.GetValueAt(product, second));
    }

    [Fact]
    public void WriteOff_TakesExpiredLotFirst()
    {
        var stock = new Stock();
        var milk = new Product("MLEKO", "Mleko", Unit.Kilogram, 1m, new Money(3m), tracksExpiry: true);
        var location = CreateLocation();
        var expired = stock.Receive(milk, location, Kg(2m), new Money(6m), Today.AddDays(-10), Today.AddDays(-1));
        stock.Receive(milk, location, Kg(5m), new Money(15m), Today, Today.AddDays(10));

        var result = stock.WriteOff(milk, Kg(2m), location);

        Assert.Same(expired, Assert.Single(result.Parts).Lot);
        Assert.Equal(Kg(5m), stock.GetQuantity(milk));
    }

    [Fact]
    public void WriteOff_MoreThanInLocation_ThrowsAndChangesNothing()
    {
        var stock = new Stock();
        var product = CreateProduct();
        var zone = CreateZone();
        var first = zone.AddLocation("A-01", 1000m);
        var second = zone.AddLocation("A-02", 1000m);
        stock.Receive(product, first, Kg(5m), new Money(20m), Today);
        stock.Receive(product, second, Kg(5m), new Money(20m), Today);

        Assert.Throws<InsufficientStockException>(() => stock.WriteOff(product, Kg(6m), first));
        Assert.Equal(Kg(10m), stock.GetQuantity(product));
    }
}
