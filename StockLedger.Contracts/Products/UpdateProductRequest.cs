namespace StockLedger.Contracts;

/// <summary>
/// Zmiana danych towaru. Zmienić można tylko pola, które nie wpływają na partie w magazynie.
/// SKU, jednostki, wagi, terminu ważności i metody wyceny zmienić się nie da.
/// </summary>
public class UpdateProductRequest
{
    /// <summary>Nowa nazwa</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Nowa kategoria</summary>
    public string Category { get; set; } = string.Empty;
    /// <summary>Nowa cena katalogowa w zł, nieujemna</summary>
    public decimal ListPrice { get; set; }
    /// <summary>Nowy minimalny stan, nieujemny</summary>
    public decimal MinStock { get; set; }
}