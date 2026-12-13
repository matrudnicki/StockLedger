using StockLedger.Core;

namespace StockLedger.Api.Seed;

/// <summary>Dane demonstracyjne ładowane przy pierwszym uruchomieniu API</summary>
public static class DemoData
{
    /// <summary>Tworzy system z towarami, magazynem, kontrahentami i przyjęciami PZ</summary>
    public static WarehouseSystem Create()
    {
        var system = new WarehouseSystem();

        var malt = system.AddProduct(new Product("SLOD", "Słód pilzneński", Unit.Kilogram, 1m, new Money(4.5m))
            { Category = "Surowce", MinStock = 100m });
        var hop = system.AddProduct(new Product("CHMIEL", "Chmiel lubelski", Unit.Kilogram, 1m, new Money(80m),
            valuation: ValuationType.WeightedAverage) { Category = "Surowce", MinStock = 10m });
        var milk = system.AddProduct(new Product("MLEKO", "Mleko 3,2%", Unit.Liter, 1.03m, new Money(3.2m),
            tracksExpiry: true) { Category = "Nabiał", MinStock = 20m });

        var warehouse = system.AddWarehouse("MAG1", "Magazyn główny");
        var dry = warehouse.AddZone("A", "Regały suche");
        var shelf1 = dry.AddLocation("A-01", 500m);
        var shelf2 = dry.AddLocation("A-02", 500m);
        var fridge = warehouse.AddZone("C", "Chłodnia").AddLocation("C-01", 300m);

        system.AddContractor(new Contractor("Słodownia Przykładowa", ContractorType.Supplier, "1234563218"));
        system.AddContractor(new Contractor("Browar Przykładowy", ContractorType.Customer, "5260250995"));

        PostReceipt(system, new DateOnly(2026, 12, 1),
            DocumentLine.ForReceipt(malt, new Quantity(120m, Unit.Kilogram), new Money(4.2m), shelf1),
            DocumentLine.ForReceipt(hop, new Quantity(4m, Unit.Kilogram), new Money(78m), shelf2));

        PostReceipt(system, new DateOnly(2026, 12, 8),
            DocumentLine.ForReceipt(malt, new Quantity(80m, Unit.Kilogram), new Money(4.8m), shelf1),
            DocumentLine.ForReceipt(hop, new Quantity(3m, Unit.Kilogram), new Money(84m), shelf2));

        PostReceipt(system, new DateOnly(2026, 12, 10),
            DocumentLine.ForReceipt(milk, new Quantity(30m, Unit.Liter), new Money(3.1m), fridge, new DateOnly(2026, 12, 20)),
            DocumentLine.ForReceipt(milk, new Quantity(20m, Unit.Liter), new Money(3.3m), fridge, new DateOnly(2026, 12, 28)));

        return system;
    }

    private static void PostReceipt(WarehouseSystem system, DateOnly date, params DocumentLine[] lines)
    {
        var document = system.CreateReceipt(date, "1234563218");
        foreach (var line in lines)
        {
            document.AddLine(line);
        }
        system.PostDocument(document.Id);
    }
}