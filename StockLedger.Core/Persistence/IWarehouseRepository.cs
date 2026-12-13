namespace StockLedger.Core;

/// <summary>Zapis i odczyt stanu systemu. Teraz plik JSON, a w przyszłości np. baza danych</summary>
public interface IWarehouseRepository
{
    /// <summary>Wczytuje zapisany stan albo zwraca null, gdy jeszcze nic nie zapisano</summary>
    WarehouseSystem? Load();

    /// <summary>Zapisuje cały stan systemu</summary>
    void Save(WarehouseSystem system);
}