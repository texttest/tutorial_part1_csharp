using System.Globalization;
using System.Text;
using TextTest.Tutorial.Supermarket.Model;

namespace TextTest.Tutorial.Supermarket;

public class ReceiptPrinter(int columns = 40)
{
    public string PrintReceipt(Receipt receipt)
    {
        var result = new StringBuilder();
        foreach (var item in receipt.Items)
        {
            result.Append(PresentReceiptItem(item));
        }
        foreach (var discount in receipt.Discounts)
        {
            result.Append(PresentDiscount(discount));
        }

        result.Append('\n');
        result.Append(PresentTotal(receipt));
        return result.ToString();
    }

    private string PresentReceiptItem(ReceiptItem item)
    {
        var line = FormatLineWithWhitespace(item.Product.Name, PresentPrice(item.TotalPrice));
        if (item.Quantity != 1)
        {
            line += $"  {PresentPrice(item.Price)} * {PresentQuantity(item)}\n";
        }
        return line;
    }

    private string PresentDiscount(Discount discount)
    {
        var name = $"{discount.Description}({discount.Product.Name})";
        return FormatLineWithWhitespace(name, PresentPrice(discount.DiscountAmount));
    }

    private string PresentTotal(Receipt receipt)
    {
        return FormatLineWithWhitespace("Total: ", PresentPrice(receipt.TotalPrice));
    }

    private string FormatLineWithWhitespace(string name, string value)
    {
        var whitespace = new string(' ', Math.Max(0, columns - name.Length - value.Length));
        return $"{name}{whitespace}{value}\n";
    }

    private static string PresentPrice(double price) => price.ToString("F2", CultureInfo.InvariantCulture);

    private static string PresentQuantity(ReceiptItem item)
    {
        return item.Product.Unit == ProductUnit.Each
            ? ((int) item.Quantity).ToString(CultureInfo.InvariantCulture)
            : item.Quantity.ToString("F3", CultureInfo.InvariantCulture) + item.Product.QuantityType;
    }
}
