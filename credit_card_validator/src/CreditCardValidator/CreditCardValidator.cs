namespace TextTest.Tutorial.CreditCardValidator;

/// <summary>
/// Checks whether a credit card number is valid, using the Luhn algorithm.
/// Ported from a Python script by PythonCircle.Com:
/// https://www.pythoncircle.com/post/485/python-script-8-validating-credit-card-number-luhns-algorithm/
/// </summary>
public static class CreditCardValidator
{
    private const string Usage = """
        usage:
            credit_card_validator credit_card_number

        example:
            credit_card_validator 34678253793

        """;

    public static int Main(string[] args)
    {
        if (args.Length < 1)
        {
            Console.Write(Usage);
            return 1;
        }
        Console.WriteLine(IsValid(args[0]) ? "true" : "false");
        return 0;
    }

    /// <summary>
    /// Starting from the rightmost digit, double every second digit, and if that gives a number
    /// over 9, add its two digits together. The number is valid if the sum of all the digits is a
    /// multiple of 10.
    /// </summary>
    public static bool IsValid(string cardNumber)
    {
        var sum = 0;
        for (var position = 0; position < cardNumber.Length; position++)
        {
            var digit = ToDigit(cardNumber[cardNumber.Length - 1 - position], cardNumber);
            if (position % 2 == 1)
            {
                digit = SumDigits(digit * 2);
            }
            sum += digit;
        }
        return sum % 10 == 0;
    }

    private static int SumDigits(int number)
    {
        return number % 10 + number / 10;
    }

    private static int ToDigit(char character, string cardNumber)
    {
        if (!char.IsAsciiDigit(character))
        {
            throw new ArgumentException($"Not a credit card number: '{cardNumber}'");
        }
        return character - '0';
    }
}
