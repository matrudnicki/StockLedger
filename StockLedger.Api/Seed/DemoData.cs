using StockLedger.Core;

namespace StockLedger.Api.Seed;

/// <summary>Dane demonstracyjne ładowane przy starcie API</summary>
public static class DemoData
{
    /// <summary>Tworzy system z przykładowymi towarami, magazynem i kontrahentami</summary>
    public static WarehouseSystem Create()
    {
        var system = new WarehouseSystem();

        system.AddProduct(new Product("SLOD", "Słód pilzneński", Unit.Kilogram, 1m, new Money(4.5m)));
        system.AddProduct(new Product("CHMIEL", "Chmiel lubelski", Unit.Kilogram, 1m, new Money(80m),
            valuation: ValuationType.WeightedAverage));
        system.AddProduct(new Product("MLEKO", "Mleko 3,2%", Unit.Liter, 1.03m, new Money(3.2m),
            tracksExpiry: true));

        var warehouse = system.AddWarehouse("MAG1", "Magazyn główny");
        var dry = warehouse.AddZone("A", "Regały suche");
        dry.AddLocation("A-01", 500m);
        dry.AddLocation("A-02", 500m);
        warehouse.AddZone("C", "Chłodnia").AddLocation("C-01", 300m);

        system.AddContractor(new Contractor("Słodownia Przykładowa", ContractorType.Supplier, "1234563218"));
        system.AddContractor(new Contractor("Browar Przykładowy", ContractorType.Customer, "5260250995"));

        return system;
    }
}