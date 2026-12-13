using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StockLedger.Core;

/// <summary>Zapisuje i wczytuje stan systemu z pliku JSON</summary>
public class JsonWarehouseRepository : IWarehouseRepository
{
    private static readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        // Enumy jako tekst ("Kilogram" zamiast 1), polskie litery bez kodowania (ł zamiast \u0142).
        Converters = { new JsonStringEnumConverter() },
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly string _filePath;

    /// <summary>Tworzy repozytorium dla podanego pliku</summary>
    /// <param name="filePath">Ścieżka pliku danych (katalog powstanie przy pierwszym zapisie)</param>
    public JsonWarehouseRepository(string filePath)
    {
        _filePath = Guard.NotBlank(filePath, nameof(filePath));
    }

    /// <inheritdoc />
    /// <exception cref="InvalidDataException">Gdy plik jest pusty albo uszkodzony</exception>
    public WarehouseSystem? Load()
    {
        if (!File.Exists(_filePath))
        {
            return null;
        }

        var json = File.ReadAllText(_filePath);
        var data = JsonSerializer.Deserialize<StoreData>(json, _options);

        if (data is null)
        {
            throw new InvalidDataException("Plik danych jest pusty albo uszkodzony.");
        }

        return WarehouseDataMapper.ToSystem(data);
    }

    /// <inheritdoc />
    public void Save(WarehouseSystem system)
    {
        ArgumentNullException.ThrowIfNull(system);

        var json = JsonSerializer.Serialize(WarehouseDataMapper.ToData(system), _options);

        var directory = Path.GetDirectoryName(Path.GetFullPath(_filePath));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Najpierw zapis do pliku tymczasowego, potem podmiana.
        // Awaria w połowie zapisu nie zostawi uszkodzonego pliku danych.
        var tempPath = _filePath + ".tmp";
        File.WriteAllText(tempPath, json);
        File.Move(tempPath, _filePath, true);
    }
}