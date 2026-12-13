using Xunit;

namespace StockLedger.Core.Tests;

public class ProductTests
{
    private static Product CreateProduct() => new("slod-pils", "Słód Pilzneński", Unit.Kilogram, 1m, new Money(4.50m));

    [Fact]
    public void Constructor_NormalizesSku()
    {
        Assert.Equal("SLOD-PILS", CreateProduct().Sku);
    }

    [Fact]
    public void Constructor_UsesFifoAndNoExpirByDefault()
    {
        var product = CreateProduct();
        Assert.Equal(ValuationType.Fifo, product.Valuation);
        Assert.False(product.TracksExpiry);
    }

    [Fact]
    public void Contructor_BlankSku_Throws()
    {
        Assert.Throws<ArgumentException>(() => new Product("", "Słód", Unit.Kilogram, 1m, new Money(1m)));
    }

    [Fact]
    public void Constructor_NonPositiveWeight_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Product("slod", "Słód", Unit.Kilogram, 0m, new Money(1m)));
    }

    [Fact]
    public void Name_SetBlanks_Throws()
    {
        var product = CreateProduct();
        Assert.Throws<ArgumentException>(() => product.Name = "");
    }

    [Fact]
    public void Name_Set_TrimsAndStoresValue()
    {
        var product = CreateProduct();
        product.Name = "Słód z Monachium";
        Assert.Equal("Słód z Monachium", product.Name);
    }
    
    [Fact]
    public void ListPrice_SetNegative_Throws()
    {
        var product = CreateProduct();
        Assert.Throws<ArgumentOutOfRangeException>(() => product.ListPrice = new Money(-1m));
    }

    [Fact]
    public void ListPrice_Set_UpdatesPrice()
    {
        var product = CreateProduct();
        product.ListPrice = new Money(5m);
        Assert.Equal(new Money(5m), product.ListPrice);
    }
    [Fact]
    public void Constructor_SetsDefaultsForNewFields()
    {
        var product = CreateProduct();

        Assert.Equal("Ogólne", product.Category);
        Assert.Equal(0m, product.MinStock);
        Assert.True(product.IsActive);
    }

    [Fact]
    public void Category_SetBlank_Throws()
    {
        var product = CreateProduct();

        Assert.Throws<ArgumentException>(() => product.Category = "  ");
    }

    [Fact]
    public void Category_Set_TrimsValue()
    {
        var product = CreateProduct();

        product.Category = "  Surowce ";

        Assert.Equal("Surowce", product.Category);
    }

    [Fact]
    public void MinStock_SetNegative_Throws()
    {
        var product = CreateProduct();

        Assert.Throws<ArgumentOutOfRangeException>(() => product.MinStock = -1m);
    }

    [Fact]
    public void MinStock_Set_UpdatesValue()
    {
        var product = CreateProduct();

        product.MinStock = 25m;

        Assert.Equal(25m, product.MinStock);
    }

    [Fact]
    public void Deactivate_ThenActivate_TogglesFlag()
    {
        var product = CreateProduct();

        product.Deactivate();
        Assert.False(product.IsActive);

        product.Activate();
        Assert.True(product.IsActive);
    }

    [Fact]
    public void MatchesText_FindsBySkuOrNameIgnoringCase()
    {
        var product = CreateProduct();

        Assert.True(product.MatchesText("pils"));
        Assert.True(product.MatchesText("PILZNE"));
        Assert.False(product.MatchesText("chmiel"));
    }
}