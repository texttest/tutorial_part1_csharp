// Test rig for TextTest.
//
// Reads one scenario from csv files in the current working directory (a TextTest sandbox):
//   catalog.csv - name,unit,price      (unit is a ProductUnit, e.g. Each or Kilo)
//   offers.csv  - name,offer,argument  (offer is a SpecialOfferType, e.g. TenPercentDiscount)
//   cart.csv    - name,quantity        (one call to AddItemQuantity per line)
// A missing file means "nothing of that kind". It then checks out the cart with the real
// Teller and prints the receipt to stdout. It makes no assertions: the approved output is the assertion.

using System.Globalization;
using TextTest.Tutorial.Supermarket;
using TextTest.Tutorial.Supermarket.Model;

var products = new Dictionary<string, Product>();
var catalog = new FakeCatalog();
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
        FindProduct(row["name"]),
        ParseNumber(row["argument"]));
}

var cart = new ShoppingCart();
foreach (var row in ReadCsv("cart.csv"))
{
    cart.AddItemQuantity(FindProduct(row["name"]), ParseNumber(row["quantity"]));
}

var receipt = teller.ChecksOutArticlesFrom(cart);
Console.Write(new ReceiptPrinter(40).PrintReceipt(receipt));

Product FindProduct(string name) =>
    products.TryGetValue(name, out var product)
        ? product
        : throw new ArgumentException($"Product not in catalog.csv: {name}");

static double ParseNumber(string text) => double.Parse(text, CultureInfo.InvariantCulture);

// Each row of the file as a dictionary, from the names in its first line to the values in the row.
static IEnumerable<Dictionary<string, string>> ReadCsv(string fileName)
{
    if (!File.Exists(fileName))
    {
        yield break;
    }
    var lines = File.ReadAllLines(fileName);
    var header = lines[0].Split(',', StringSplitOptions.TrimEntries);
    foreach (var line in lines.Skip(1).Where(line => !string.IsNullOrWhiteSpace(line)))
    {
        var values = line.Split(',', StringSplitOptions.TrimEntries);
        yield return header.Zip(values).ToDictionary(column => column.First, column => column.Second);
    }
}
