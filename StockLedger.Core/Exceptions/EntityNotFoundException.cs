namespace StockLedger.Core;

/// <summary>Nie znaleziono obiektu o podanym kluczu (np. towaru o danym SKU)</summary>
public class EntityNotFoundException : DomainException
{
    /// <summary>Tworzy wyjątek braku obiektu</summary>
    /// <param name="entityName">Rodzaj obiektu, np. "Towar"</param>
    /// <param name="key">Klucz, którego szukano</param>
    public EntityNotFoundException(string entityName, string key)
        : base($"{entityName} o kluczu {key} nie istnieje.")
    {
        EntityName = entityName;
        Key = key;
    }

    /// <summary>Rodzaj szukanego obiektu</summary>
    public string EntityName { get; }

    /// <summary>Klucz, którego szukano</summary>
    public string Key { get; }
}