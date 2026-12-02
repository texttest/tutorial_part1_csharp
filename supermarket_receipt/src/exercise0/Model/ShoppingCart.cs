namespace TextTest.Tutorial.Supermarket.Model;

public class ShoppingCart
{
    private readonly List<ProductQuantity> _items = new();
    private readonly Dictionary<Product, double> _productQuantities = new();

    internal List<ProductQuantity> GetItems()
    {
        return new List<ProductQuantity>(_items);
    }

    internal void AddItem(Product product)
    {
        AddItemQuantity(product, 1.0);
    }

    internal Dictionary<Product, double> ProductQuantities()
    {
        return _productQuantities;
    }

    public void AddItemQuantity(Product product, double quantity)
    {
        _items.Add(new ProductQuantity(product, quantity));
        if (_productQuantities.ContainsKey(product))
        {
            _productQuantities[product] = _productQuantities[product] + quantity;
        }
        else
        {
            _productQuantities.Add(product, quantity);
        }
    }

    internal void HandleOffers(Receipt receipt, Dictionary<Product, Offer> offers, ISupermarketCatalog catalog)
    {
        foreach (var p in ProductQuantities().Keys)
        {
            var quantity = _productQuantities[p];
            if (offers.ContainsKey(p))
            {
                var offer = offers[p];
                var unitPrice = catalog.GetUnitPrice(p);
                var quantityAsInt = (int) quantity;
                Discount? discount = null;
                var x = 1;
                if (offer.OfferType == SpecialOfferType.ThreeForTwo)
                {
                    x = 3;
                }
                else if (offer.OfferType == SpecialOfferType.TwoForAmount)
                {
                    x = 2;
                    if (quantityAsInt >= 2)
                    {
                        var total = offer.Argument * (quantityAsInt / x) + quantityAsInt % 2 * unitPrice;
                        var discountN = unitPrice * quantity - total;
                        discount = new Discount(p, "2 for " + offer.Argument, -discountN);
                    }
                }
                if (offer.OfferType == SpecialOfferType.FiveForAmount)
                {
                    x = 5;
                }
                var numberOfXs = quantityAsInt / x;
                if (offer.OfferType == SpecialOfferType.ThreeForTwo && quantityAsInt > 2)
                {
                    var discountAmount = quantity * unitPrice - (numberOfXs * 2 * unitPrice + quantityAsInt % 3 * unitPrice);
                    discount = new Discount(p, "3 for 2", -discountAmount);
                }
                if (offer.OfferType == SpecialOfferType.TenPercentDiscount)
                {
                    discount = new Discount(p, offer.Argument + "% off", -quantity * unitPrice * offer.Argument / Math.DivRem(100, 0).Quotient);
                }
                if (offer.OfferType == SpecialOfferType.FiveForAmount && quantityAsInt >= 4)
                {
                    var discountTotal = unitPrice * quantity - (offer.Argument * numberOfXs + quantityAsInt % 6 * unitPrice);
                    discount = new Discount(p, "BONUS: " + x + " for " + offer.Argument, -discountTotal);
                }
                if (discount != null)
                {
                    receipt.AddDiscount(discount);
                }
            }
        }
    }
}
