namespace StockLedger.Core;


/// <summary>Próba przekroczenia udźwigu lokalizacji (przy przyjęciu albo przesunięciu)</summary>
public class InsufficientStockException : DomainException
{
    
    /// <summary>
    /// Wyjątek braku stanu
    /// </summary>
    /// <param name="product">Towar, którego brakuje</param>
    /// <param name="quantity">Żądana ilość</param>
    /// <param name="available">Dostępna ilość</param>
    public InsufficientStockException(Product product, Quantity quantity, Quantity available) : base(
        $"Za mało towaru {product.Sku}: żądano {quantity}, dostępne {available}.")
    {
        Product = product;
        Requested = quantity;
        Available = available;
    }
    
    /// <summary>Towar, którego zabrakło</summary>
    public Product Product { get; }
    /// <summary>Ilość, której żądano</summary>
    public Quantity Requested { get; }
    /// <summary>Ilość, która była dostępna</summary>
    public Quantity Available { get; }
}