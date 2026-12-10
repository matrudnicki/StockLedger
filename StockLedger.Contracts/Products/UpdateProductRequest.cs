namespace StockLedger.Contracts;

/// <summary>
/// Zmiana danych towaru. Zmienić można tylko pola, które nie wpływają na partie w magazynie.
/// SKU, jednostki, wagi, terminu ważności i metody wyceny zmienić się nie da.
/// </summary>
public class UpdateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal ListPrice { get; set; }
    public decimal MinStock { get; set; }  
}