using System.Globalization;
using TextTest.Tutorial.Supermarket.Model;

namespace TextTest.Tutorial.Supermarket;

/// <summary>
/// Test rig for TextTest.
/// <para>
/// Reads one scenario from csv files in the current working directory (a TextTest sandbox):
/// <list type="bullet">
///     <item>catalog.csv - name,unit,price      (unit is a ProductUnit, e.g. Each or Kilo)</item>
///     <item>offers.csv  - name,offer,argument  (offer is a SpecialOfferType, e.g. TenPercentDiscount)</item>
///     <item>cart.csv    - name,quantity        (one call to AddItemQuantity per line)</item>
/// </list>
/// A missing file means "nothing of that kind". It then checks out the cart with the real
/// Teller and prints the receipt to stdout. It makes no assertions: the approved output is the assertion.
/// </para>
/// </summary>
public static class TestRig
{
    public static void Main()
    {
        var products = new Dictionary<string, Product>();
        ISupermarketCatalog catalog = new FakeCatalog();
        foreach (var row in ReadCsv("catalog.csv"))
        {
            var product = new Product(row["name"], Enum.Parse<ProductUnit>(row["unit"]));
            products[product.Name] = product;
            catalog.AddProduct(product, ParseNumber(row["price"]));
        }

        var teller = new Teller(catalog);
        foreach (var row in ReadCsv("offers.csv"))
        {
            teller.AddSpecialOffer(
                Enum.Parse<SpecialOfferType>(row["offer"]),
                FindProduct(products, row["name"]),
                ParseNumber(row["argument"]));
        }

        var cart = new ShoppingCart();
        foreach (var row in ReadCsv("cart.csv"))
        {
            cart.AddItemQuantity(FindProduct(products, row["name"]), ParseNumber(row["quantity"]));
        }

        var receipt = teller.ChecksOutArticlesFrom(cart);
        Console.Write(new ReceiptPrinter(40).PrintReceipt(receipt));
    }

    private static Product FindProduct(Dictionary<string, Product> products, string name)
    {
        if (!products.TryGetValue(name, out var product))
        {
            throw new ArgumentException("Product not in catalog.csv: " + name);
        }
        return product;
    }

    private static double ParseNumber(string text)
    {
        return double.Parse(text, CultureInfo.InvariantCulture);
    }

    private static List<Dictionary<string, string>> ReadCsv(string fileName)
    {
        var rows = new List<Dictionary<string, string>>();
        if (!File.Exists(fileName))
        {
            return rows;
        }
        var lines = File.ReadAllLines(fileName);
        var header = lines[0].Split(',');
        foreach (var line in lines.Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }
            var values = line.Split(',');
            var row = new Dictionary<string, string>();
            for (var i = 0; i < header.Length; i++)
            {
                row[header[i].Trim()] = values[i].Trim();
            }
            rows.Add(row);
        }
        return rows;
    }
}
