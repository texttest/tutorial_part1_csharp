namespace TextTest.Tutorial.Supermarket.Model;

public class ReceiptItem
{
    internal ReceiptItem(Product p, double quantity, double price, double totalPrice)
    {
        Product = p;
        Quantity = quantity;
        Price = price;
        TotalPrice = totalPrice;
    }

    public Product Product { get; }
    public double Price { get; }
    public double TotalPrice { get; }
    public double Quantity { get; }

    public override bool Equals(object? obj)
    {
        return obj is ReceiptItem that &&
               that.Price.Equals(Price) &&
               that.TotalPrice.Equals(TotalPrice) &&
               that.Quantity.Equals(Quantity) &&
               Equals(Product, that.Product);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Product, Price, TotalPrice, Quantity);
    }
}
