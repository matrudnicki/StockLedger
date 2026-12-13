namespace StockLedger.Core;

/// <summary>
/// Dokument magazynowy, klasa bazowa dla PZ, WZ i MM. Najpierw jest roboczy,
/// a po zaksięgowaniu zmienia stan magazynu i dostaje numer.
/// </summary>
public abstract class Document
{
    private readonly List<DocumentLine> _lines = new();

    /// <summary>Tworzy roboczy dokument</summary>
    /// <param name="date">Data dokumentu</param>
    /// <param name="contractor">Kontrahent albo null (MM go nie ma)</param>
    protected Document(DateOnly date, Contractor? contractor)
    {
        Id = Guid.NewGuid();
        Date = date;
        Contractor = contractor;
        Status = DocumentStatus.Draft;
    }

    /// <summary>Identyfikator nadany od razu, bo roboczy dokument nie ma jeszcze numeru</summary>
    public Guid Id { get; private set; }
    /// <summary>Numer, np. PZ/2026/0001. Null do czasu zaksięgowania</summary>
    public string? Number { get; private set; }
    /// <summary>Data dokumentu</summary>
    public DateOnly Date { get; }
    /// <summary>Status: roboczy, zaksięgowany albo anulowany</summary>
    public DocumentStatus Status { get; private set; }
    /// <summary>Kontrahent albo null (przesunięcie MM go nie ma)</summary>
    public Contractor? Contractor { get; }
    /// <summary>Linie dokumentu</summary>
    public IReadOnlyList<DocumentLine> Lines => _lines;
    /// <summary>Rodzaj dokumentu w numerze: PZ, WZ albo MM</summary>
    public abstract string Prefix { get; }
    /// <summary>Sprawdza, czy linia pasuje do tego rodzaju dokumentu</summary>
    protected abstract void ValidateLine(DocumentLine line);
    /// <summary>Wykonuje operacje magazynowe dla wszystkich linii</summary>
    protected abstract void Apply(Stock stock);
    /// <summary>Dopisuje do listy ruchy tego dokumentu dla podanego towaru</summary>
    protected abstract void AddMovements(Product product, List<StockMovement> movements);

    /// <summary>Dodaje linię do roboczego dokumentu</summary>
    /// <exception cref="InvalidDocumentStateException">Gdy dokument nie jest roboczy</exception>
    public void AddLine(DocumentLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        RequireDraft("dodać linii");

        ValidateLine(line);
        _lines.Add(line);
    }

    /// <summary>Usuwa linię o podanym numerze (liczonym od zera) z roboczego dokumentu</summary>
    /// <exception cref="InvalidDocumentStateException">Gdy dokument nie jest roboczy</exception>
    public void RemoveLine(int index)
    {
        RequireDraft("usunąć linii");

        if (index < 0 || index >= _lines.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), index, "Nie ma linii o takim numerze.");
        }

        _lines.RemoveAt(index);
    }

    /// <summary>
    /// Księguje dokument: zmienia stan magazynu, nadaje numer i blokuje dalsze zmiany.
    /// Wszystko albo nic: gdy któraś linia się nie powiedzie, magazyn wraca do stanu sprzed księgowania.
    /// </summary>
    /// <exception cref="InvalidDocumentStateException">Gdy dokument nie jest roboczy albo jest pusty</exception>
    public void Post(Stock stock)
    {
        ArgumentNullException.ThrowIfNull(stock);
        RequireDraft("zaksięgować");

        if (_lines.Count == 0)
        {
            throw new InvalidDocumentStateException("Nie można zaksięgować pustego dokumentu.");
        }

        var snapshot = stock.CreateSnapshot();
        try
        {
            Apply(stock);
        }
        catch
        {
            stock.Restore(snapshot);
            throw;
        }

        Number = DocumentNumbering.Next(Prefix, Date.Year);
        Status = DocumentStatus.Posted;
    }

    /// <summary>Anuluje roboczy dokument. Zaksięgowanego anulować nie można</summary>
    /// <exception cref="InvalidDocumentStateException">Gdy dokument nie jest roboczy</exception>
    public void Cancel()
    {
        RequireDraft("anulować");

        Status = DocumentStatus.Cancelled;
    }
    /// <summary>Ruchy magazynowe tego dokumentu dla podanego towaru. Pusta lista, dopóki dokument nie jest zaksięgowany</summary>
    public IReadOnlyList<StockMovement> GetMovements(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        var movements = new List<StockMovement>();
        if (Status == DocumentStatus.Posted)
        {
            AddMovements(product, movements);
        }
        return movements;
    }
    /// <summary>Przywraca identyfikator zapisany w pliku (używane tylko przy odczycie danych)</summary>
    internal void RestoreId(Guid id)
    {
        Id = id;
    }
    /// <summary>Przywraca numer zapisany w pliku (używane tylko przy odczycie danych)</summary>
    internal void RestoreNumber(string? number)
    {
        if (number is not null)
        {
            Number = number;
        }
    }

    /// <inheritdoc />
    public override string ToString() => Number ?? $"{Prefix} (roboczy)";

    private void RequireDraft(string action)
    {
        if (Status != DocumentStatus.Draft)
        {
            throw new InvalidDocumentStateException(
                $"Nie można {action}: dokument jest {StatusName(Status)}.");
        }
    }

    private static string StatusName(DocumentStatus status)
    {
        if (status == DocumentStatus.Posted)
        {
            return "zaksięgowany";
        }

        if (status == DocumentStatus.Cancelled)
        {
            return "anulowany";
        }

        return "roboczy";
    }
}