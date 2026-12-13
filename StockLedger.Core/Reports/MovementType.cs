namespace StockLedger.Core;

/// <summary>Rodzaj ruchu w kartotece towaru</summary>
public enum MovementType
{
    /// <summary>Przychód: towar wszedł do magazynu (PZ)</summary>
    Receipt,
    /// <summary>Rozchód: towar wyszedł z magazynu (WZ)</summary>
    Issue,
    /// <summary>Przesunięcie między lokalizacjami (MM), stan magazynu bez zmian</summary>
    Transfer
}