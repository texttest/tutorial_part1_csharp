using TextTest.Tutorial.Supermarket.Model;

namespace TextTest.Tutorial.Supermarket;

public class FakeCatalog : ISupermarketCatalog
{
    private readonly Dictionary<string, double> _prices = [];

    public void AddProduct(Product product, double price)
    {
        _prices[product.Name] = price;
    }

    public double GetUnitPrice(Product product) => _prices[product.Name];
}
