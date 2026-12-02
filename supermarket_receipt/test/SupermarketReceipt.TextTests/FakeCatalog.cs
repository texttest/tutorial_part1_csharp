namespace TextTest.Tutorial.Supermarket;

public class FakeCatalog : ISupermarketCatalog
{
    private readonly Dictionary<string, Product> _products = [];
    private readonly Dictionary<string, double> _prices = [];

    public void AddProduct(Product product, double price)
    {
        _products[product.Name] = product;
        _prices[product.Name] = price;
    }

    public double GetUnitPrice(Product product) => _prices[product.Name];

    public Product FindProduct(string name) =>
        _products.TryGetValue(name, out var product)
            ? product
            : throw new ArgumentException($"Product not in catalog.csv: {name}");
}
