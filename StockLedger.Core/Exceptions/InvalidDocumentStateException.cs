namespace StockLedger.Core;

/// <summary>Operacja niedozwolona w obecnym statusie dokumentu (np. księgowanie już zaksięgowanego)</summary>
public class InvalidDocumentStateException : DomainException
{
    /// <summary>Tworzy wyjątek z opisem niedozwolonej operacji</summary>
    public InvalidDocumentStateException(string message) : base(message)
    {
    }
}