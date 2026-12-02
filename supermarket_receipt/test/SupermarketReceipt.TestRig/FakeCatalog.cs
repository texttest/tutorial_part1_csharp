using TextTest.Tutorial.Supermarket.Model;

namespace TextTest.Tutorial.Supermarket;

public class FakeCatalog : ISupermarketCatalog
{
    private readonly Dictionary<string, Product> _products = new();
    private readonly Dictionary<string, double> _prices = new();

    public void AddProduct(Product product, double price)
    {
        _products[product.Name] = product;
        _prices[product.Name] = price;
    }

    public double GetUnitPrice(Product p)
    {
        return _prices[p.Name];
    }
}
