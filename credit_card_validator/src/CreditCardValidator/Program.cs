// Checks whether a credit card number is valid, using the Luhn algorithm.
// Ported from a Python script by PythonCircle.Com:
// https://www.pythoncircle.com/post/485/python-script-8-validating-credit-card-number-luhns-algorithm/

const string Usage = """
    usage:
        credit_card_validator credit_card_number

    example:
        credit_card_validator 34678253793

    """;

if (args.Length < 1)
{
    Console.Write(Usage);
    return 1;
}
Console.WriteLine(IsValid(args[0]) ? "true" : "false");
return 0;

// Starting from the rightmost digit, double every second digit, and if that gives a number
// over 9, add its two digits together. The number is valid if the sum of all the digits is a
// multiple of 10.
static bool IsValid(string cardNumber)
{
    var sum = 0;
    for (var position = 0; position < cardNumber.Length; position++)
    {
        var digit = ToDigit(cardNumber[^(position + 1)], cardNumber);
        if (position % 2 == 1)
        {
            digit = SumDigits(digit * 2);
        }
        sum += digit;
    }
    return sum % 10 == 0;
}

static int SumDigits(int number) => number % 10 + number / 10;

static int ToDigit(char character, string cardNumber)
{
    if (!char.IsAsciiDigit(character))
    {
        throw new ArgumentException($"Not a credit card number: '{cardNumber}'");
    }
    return character - '0';
}
