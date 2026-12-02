namespace TextTest.Tutorial.Supermarket.Model;

public class Teller(ISupermarketCatalog catalog)
{
    private readonly Dictionary<Product, Offer> _offers = [];

    public void AddSpecialOffer(SpecialOfferType offerType, Product product, double argument)
    {
        _offers[product] = new Offer(offerType, product, argument);
    }

    public Receipt ChecksOutArticlesFrom(ShoppingCart theCart)
    {
        var receipt = new Receipt();
        foreach (var (p, quantity) in theCart.Items)
        {
            var unitPrice = catalog.GetUnitPrice(p);
            var price = quantity * unitPrice;
            receipt.AddProduct(p, quantity, unitPrice, price);
        }
        theCart.HandleOffers(receipt, _offers, catalog);

        return receipt;
    }
}
