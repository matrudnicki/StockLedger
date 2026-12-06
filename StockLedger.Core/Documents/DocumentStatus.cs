namespace StockLedger.Core;

/// <summary>Status dokumentu magazynowego</summary>
public enum DocumentStatus
{
    /// <summary>Roboczy: można dodawać i usuwać linie, magazyn jest nietknięty</summary>
    Draft,

    /// <summary>Zaksięgowany: stan magazynu zmieniony, dokumentu nie można już zmienić</summary>
    Posted,

    /// <summary>Anulowany roboczy dokument, który nigdy nie zmienił magazynu</summary>
    Cancelled
}