namespace TextTest.Tutorial.Supermarket.Model;

public class Product
{
    public Product(string name, ProductUnit unit) : this(name, unit, null)
    {
    }

    /// <param name="name">the product's name</param>
    /// <param name="unit">whether it's sold by the item or by weight</param>
    /// <param name="quantityType">printed after the quantity of a loose weight product on the receipt, e.g. " kg"</param>
    public Product(string name, ProductUnit unit, string? quantityType)
    {
        Name = name;
        Unit = unit;
        QuantityType = unit == ProductUnit.Kilo ? " KG" : quantityType ?? "";
    }

    public string Name { get; }
    public ProductUnit Unit { get; }
    public string QuantityType { get; }

    public override bool Equals(object? obj)
    {
        return obj is Product product &&
               Name == product.Name &&
               Unit == product.Unit;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Name, Unit);
    }
}
