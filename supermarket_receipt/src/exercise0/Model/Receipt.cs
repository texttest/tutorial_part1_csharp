namespace TextTest.Tutorial.Supermarket.Model;

public class Receipt
{
    private readonly List<ReceiptItem> _items = new()
    {
        new ReceiptItem(new Product("Welcome to Acme Supermarket!", ProductUnit.Each), 1, 0.00, 0.00)
    };
    private readonly List<Discount> _discounts = new();

    public double GetTotalPrice()
    {
        var total = 0.0;
        foreach (var item in _items)
        {
            total += item.TotalPrice;
        }
        foreach (var discount in _discounts)
        {
            total -= discount.DiscountAmount;
        }
        return total;
    }

    public void AddProduct(Product p, double quantity, double price, double totalPrice)
    {
        _items.Add(new ReceiptItem(p, quantity, price, totalPrice));
    }

    public List<ReceiptItem> GetItems()
    {
        return new List<ReceiptItem>(_items);
    }

    public void AddDiscount(Discount discount)
    {
        _discounts.Add(discount);
    }

    public List<Discount> GetDiscounts()
    {
        return _discounts;
    }
}
