namespace TextTest.Tutorial.Supermarket.Model;

public class Receipt
{
    private readonly List<ReceiptItem> _items =
        [new ReceiptItem(new Product("Welcome to Acme Supermarket!", ProductUnit.Each), 1, 0.00, 0.00)];
    private readonly List<Discount> _discounts = [];

    public IReadOnlyList<ReceiptItem> Items => _items;
    public IReadOnlyList<Discount> Discounts => _discounts;

    public double TotalPrice
    {
        get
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
    }

    public void AddProduct(Product p, double quantity, double price, double totalPrice)
    {
        _items.Add(new ReceiptItem(p, quantity, price, totalPrice));
    }

    public void AddDiscount(Discount discount)
    {
        _discounts.Add(discount);
    }
}
