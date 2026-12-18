namespace Samples.SingleResponsibility;

public static class Demo
{
    public static void Main()
    {
        var due = Pricing.AfterDiscount(101, 0.11m);
        Console.WriteLine(Receipt.Render(due));
    }
}

public static class Pricing
{
    public static int AfterDiscount(int cents, decimal rate)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(cents);
        if (rate is < 0 or > 1)
            throw new ArgumentOutOfRangeException(nameof(rate));

        return (int)decimal.Round(cents * (1 - rate), 0, MidpointRounding.AwayFromZero);
    }
}

public static class Receipt
{
    public static string Render(int cents) => $"Due: {cents} cents";
}
