namespace StockLedger.Core;

/// <summary>Cała zawartość pliku danych</summary>
internal sealed class StoreData
{
    public List<ProductData> Products { get; set; } = new();
    public List<WarehouseData> Warehouses { get; set; } = new();
    public List<ContractorData> Contractors { get; set; } = new();
    public List<DocumentData> Documents { get; set; } = new();
    public List<StocktakeData> Stocktakes { get; set; } = new();
    /// <summary>Identyfikatory zaksięgowanych dokumentów w kolejności księgowania</summary>
    public List<Guid> PostingOrder { get; set; } = new();

    
}