using System.Globalization;
using System.Text;
using TextTest.Tutorial.Supermarket.Model;

namespace TextTest.Tutorial.Supermarket;

public class ReceiptPrinter
{
    private readonly int _columns;

    public ReceiptPrinter() : this(40)
    {
    }

    public ReceiptPrinter(int columns)
    {
        _columns = columns;
    }

    public string PrintReceipt(Receipt receipt)
    {
        var result = new StringBuilder();
        foreach (var item in receipt.GetItems())
        {
            var receiptItem = PresentReceiptItem(item);
            result.Append(receiptItem);
        }
        foreach (var discount in receipt.GetDiscounts())
        {
            var discountPresentation = PresentDiscount(discount);
            result.Append(discountPresentation);
        }

        result.Append('\n');
        result.Append(PresentTotal(receipt));
        return result.ToString();
    }

    private string PresentReceiptItem(ReceiptItem item)
    {
        var totalPricePresentation = PresentPrice(item.TotalPrice);
        var name = item.Product.Name;

        var line = FormatLineWithWhitespace(name, totalPricePresentation);

        if (item.Quantity != 1)
        {
            line += "  " + PresentPrice(item.Price) + " * " + PresentQuantity(item) + "\n";
        }
        return line;
    }

    private string PresentDiscount(Discount discount)
    {
        var name = discount.Description + "(" + discount.Product.Name + ")";
        var value = PresentPrice(discount.DiscountAmount);

        return FormatLineWithWhitespace(name, value);
    }

    private string PresentTotal(Receipt receipt)
    {
        var name = "Total: ";
        var value = PresentPrice(receipt.GetTotalPrice());
        return FormatLineWithWhitespace(name, value);
    }

    private string FormatLineWithWhitespace(string name, string value)
    {
        var line = new StringBuilder();
        line.Append(name);
        var whitespaceSize = _columns - name.Length - value.Length;
        for (var i = 0; i < whitespaceSize; i++)
        {
            line.Append(' ');
        }
        line.Append(value);
        line.Append('\n');
        return line.ToString();
    }

    private static string PresentPrice(double price)
    {
        return price.ToString("F2", CultureInfo.InvariantCulture);
    }

    private static string PresentQuantity(ReceiptItem item)
    {
        return item.Product.Unit == ProductUnit.Each
            ? ((int) item.Quantity).ToString(CultureInfo.InvariantCulture)
            : item.Quantity.ToString("F3", CultureInfo.InvariantCulture) + item.Product.QuantityType;
    }
}
