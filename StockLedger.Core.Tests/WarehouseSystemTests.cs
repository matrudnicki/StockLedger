namespace StockLedger.Core.Tests;

public class WarehouseSystemTests
{
    private static Product CreateProduct(string sku = "SLOD") =>
        new(sku, "Towar " + sku, Unit.Kilogram, 1m, new Money(4m));

    [Fact]
    public void AddProduct_AddsToCatalog()
    {
        var system = new WarehouseSystem();
        var product = CreateProduct();

        system.AddProduct(product);

        Assert.Single(system.Products);
        Assert.Same(product, system.Products[0]);
    }

    [Fact]
    public void AddProduct_DuplicateSkuIgnoringCase_Throws()
    {
        var system = new WarehouseSystem();
        system.AddProduct(CreateProduct("slod"));

        Assert.Throws<DuplicateCodeException>(() => system.AddProduct(CreateProduct("SLOD")));
        Assert.Single(system.Products);
    }

    [Fact]
    public void GetProduct_IgnoresCaseAndSpaces()
    {
        var system = new WarehouseSystem();
        var product = system.AddProduct(CreateProduct("SLOD"));

        Assert.Same(product, system.GetProduct("  slod "));
    }

    [Fact]
    public void GetProduct_Missing_ThrowsEntityNotFound()
    {
        var system = new WarehouseSystem();

        var exception = Assert.Throws<EntityNotFoundException>(() => system.GetProduct("BRAK"));

        Assert.Equal("Towar", exception.EntityName);
        Assert.Equal("BRAK", exception.Key);
    }

    [Fact]
    public void AddWarehouse_DuplicateCode_Throws()
    {
        var system = new WarehouseSystem();
        system.AddWarehouse("mag1", "Główny");

        Assert.Throws<DuplicateCodeException>(() => system.AddWarehouse("MAG1", "Inny"));
    }

    [Fact]
    public void GetWarehouse_Missing_Throws()
    {
        var system = new WarehouseSystem();

        Assert.Throws<EntityNotFoundException>(() => system.GetWarehouse("MAG9"));
    }

    [Fact]
    public void GetLocation_FindsByFullCodeIgnoringCase()
    {
        var system = new WarehouseSystem();
        var warehouse = system.AddWarehouse("mag1", "Główny");
        var location = warehouse.AddZone("a", "Suche").AddLocation("a-01", 100m);

        Assert.Same(location, system.GetLocation("mag1/a/a-01"));
    }

    [Fact]
    public void GetLocation_Missing_Throws()
    {
        var system = new WarehouseSystem();
        system.AddWarehouse("MAG1", "Główny");

        Assert.Throws<EntityNotFoundException>(() => system.GetLocation("MAG1/A/A-01"));
    }

    [Fact]
    public void AddContractor_DuplicateTaxId_Throws()
    {
        var system = new WarehouseSystem();
        system.AddContractor(new Contractor("Firma A", ContractorType.Supplier, "1234563218"));

        Assert.Throws<DuplicateCodeException>(
            () => system.AddContractor(new Contractor("Firma B", ContractorType.Customer, "123-456-32-18")));
        Assert.Single(system.Contractors);
    }

    [Fact]
    public void GetContractor_FindsByTaxIdWithSeparators()
    {
        var system = new WarehouseSystem();
        var contractor = system.AddContractor(new Contractor("Firma", ContractorType.Supplier, "1234563218"));

        Assert.Same(contractor, system.GetContractor("123-456-32-18"));
    }

    [Fact]
    public void GetContractor_Missing_Throws()
    {
        var system = new WarehouseSystem();

        var exception = Assert.Throws<EntityNotFoundException>(() => system.GetContractor("5260250995"));

        Assert.Equal("Kontrahent", exception.EntityName);
        Assert.Equal("5260250995", exception.Key);
    }

    [Fact]
    public void EntityNotFoundException_IsDomainException()
    {
        var exception = new EntityNotFoundException("Towar", "X");

        Assert.IsAssignableFrom<DomainException>(exception);
    }
    [Fact]
    public void CreateReceipt_AddsDraftDocument()
    {
        var system = new WarehouseSystem();
        system.AddContractor(new Contractor("Dostawca", ContractorType.Supplier, "1234563218"));

        var document = system.CreateReceipt(new DateOnly(2026, 12, 4), "123-456-32-18");

        Assert.Same(document, Assert.Single(system.Documents));
        Assert.Equal(DocumentStatus.Draft, document.Status);
    }

    [Fact]
    public void CreateReceipt_ForCustomer_ThrowsAndAddsNothing()
    {
        var system = new WarehouseSystem();
        system.AddContractor(new Contractor("Sklep", ContractorType.Customer, "5260250995"));

        Assert.Throws<DomainException>(() => system.CreateReceipt(new DateOnly(2026, 12, 4), "5260250995"));
        Assert.Empty(system.Documents);
    }

    [Fact]
    public void GetDocument_Missing_Throws()
    {
        var system = new WarehouseSystem();

        Assert.Throws<EntityNotFoundException>(() => system.GetDocument(Guid.NewGuid()));
    }

    [Fact]
    public void PostDocument_ChangesStockAndAssignsNumber()
    {
        var system = new WarehouseSystem();
        var product = system.AddProduct(CreateProduct());
        var location = system.AddWarehouse("MAG1", "Główny").AddZone("A", "Suche").AddLocation("A-01", 1000m);
        system.AddContractor(new Contractor("Dostawca", ContractorType.Supplier, "1234563218"));
        var document = system.CreateReceipt(new DateOnly(2026, 12, 4), "1234563218");
        document.AddLine(DocumentLine.ForReceipt(product, new Quantity(10m, Unit.Kilogram), new Money(4m), location));

        system.PostDocument(document.Id);

        Assert.Equal(DocumentStatus.Posted, document.Status);
        Assert.NotNull(document.Number);
        Assert.Equal(new Quantity(10m, Unit.Kilogram), system.Stock.GetQuantity(product));
    }
        [Fact]
    public void FindProducts_FiltersBySearchAndCategory()
    {
        var system = new WarehouseSystem();
        system.AddProduct(CreateProduct("SLOD")).Category = "Surowce";
        system.AddProduct(CreateProduct("CHMIEL")).Category = "Surowce";
        system.AddProduct(CreateProduct("MLEKO")).Category = "Nabiał";

        Assert.Equal(2, system.FindProducts(null, "surowce", false).Count);
        Assert.Equal("CHMIEL", Assert.Single(system.FindProducts("chm", null, false)).Sku);
        Assert.Equal("MLEKO", Assert.Single(system.FindProducts("towar", "Nabiał", false)).Sku);
        Assert.Equal(3, system.FindProducts("", "", false).Count);
    }

    [Fact]
    public void FindProducts_SkipsInactiveUnlessAsked()
    {
        var system = new WarehouseSystem();
        system.AddProduct(CreateProduct("SLOD"));
        system.AddProduct(CreateProduct("CHMIEL")).Deactivate();

        Assert.Single(system.FindProducts(null, null, false));
        Assert.Equal(2, system.FindProducts(null, null, true).Count);
    }

    [Fact]
    public void RemoveProduct_WithoutHistory_Removes()
    {
        var system = new WarehouseSystem();
        system.AddProduct(CreateProduct("SLOD"));

        system.RemoveProduct("slod");

        Assert.Empty(system.Products);
    }

    [Fact]
    public void RemoveProduct_UsedInDocument_ThrowsAndKeepsProduct()
    {
        var system = new WarehouseSystem();
        var product = system.AddProduct(CreateProduct());
        var location = system.AddWarehouse("MAG1", "Główny").AddZone("A", "Suche").AddLocation("A-01", 1000m);
        system.AddContractor(new Contractor("Dostawca", ContractorType.Supplier, "1234563218"));
        var document = system.CreateReceipt(new DateOnly(2026, 12, 10), "1234563218");
        document.AddLine(DocumentLine.ForReceipt(product, new Quantity(1m, Unit.Kilogram), new Money(4m), location));

        Assert.Throws<DomainException>(() => system.RemoveProduct("SLOD"));
        Assert.Single(system.Products);
    }

    [Fact]
    public void RemoveProduct_WithStock_Throws()
    {
        var system = new WarehouseSystem();
        var product = system.AddProduct(CreateProduct());
        var location = system.AddWarehouse("MAG1", "Główny").AddZone("A", "Suche").AddLocation("A-01", 1000m);
        system.Stock.Receive(product, location, new Quantity(1m, Unit.Kilogram), new Money(4m), new DateOnly(2026, 12, 10));

        Assert.Throws<DomainException>(() => system.RemoveProduct("SLOD"));
    }
}