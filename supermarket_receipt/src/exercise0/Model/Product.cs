namespace TextTest.Tutorial.Supermarket.Model;

/// <summary>Two products are the same if they have the same name and unit.</summary>
/// <param name="name">The product's name.</param>
/// <param name="unit">Whether it's sold by the item or by weight.</param>
/// <param name="quantityType">Printed after the quantity of a loose weight product on the receipt, e.g. " kg".</param>
public class Product(string name, ProductUnit unit, string? quantityType = null)
{
    public string Name { get; } = name;
    public ProductUnit Unit { get; } = unit;
    public string QuantityType { get; } = unit == ProductUnit.Kilo ? " KG" : quantityType ?? "";

    public override bool Equals(object? obj) => obj is Product product && Name == product.Name && Unit == product.Unit;

    public override int GetHashCode() => HashCode.Combine(Name, Unit);
}
