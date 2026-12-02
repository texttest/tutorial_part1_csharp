// Test rig for TextTest.
//
// Reads one scenario from csv files in the current working directory (a TextTest sandbox):
//   catalog.csv - name,unit,price      (unit is a ProductUnit, e.g. Each or Kilo)
//   offers.csv  - name,offer,argument  (offer is a SpecialOfferType, e.g. TenPercentDiscount)
//   cart.csv    - name,quantity        (one call to AddItemQuantity per line)
// A missing file means "nothing of that kind". It then checks out the cart with the real
// Teller and prints the receipt to stdout. It makes no assertions: the approved output is the assertion.

using TextTest.Tutorial.Supermarket;

var catalog = new FakeCatalog();
foreach (var row in CsvFile.ReadRows("catalog.csv"))
{
    catalog.AddProduct(new Product(row["name"], row.Enum<ProductUnit>("unit")), row.Number("price"));
}

var teller = new Teller(catalog);
foreach (var row in CsvFile.ReadRows("offers.csv"))
{
    teller.AddSpecialOffer(row.Enum<SpecialOfferType>("offer"), catalog.FindProduct(row["name"]), row.Number("argument"));
}

var cart = new ShoppingCart();
foreach (var row in CsvFile.ReadRows("cart.csv"))
{
    cart.AddItemQuantity(catalog.FindProduct(row["name"]), row.Number("quantity"));
}

var receipt = teller.ChecksOutArticlesFrom(cart);
Console.Write(new ReceiptPrinter().PrintReceipt(receipt));
