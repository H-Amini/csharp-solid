namespace Samples.OpenClosed;

public static class Demo
{
    public static void Main()
    {
        var gate = new Approval(new Limit(500), new VerifiedOnly());
        Console.WriteLine($"Approved: {gate.Allows(new Request(300, false))}");
    }
}

public sealed record Request(int Amount, bool Verified);

public interface IRule
{
    bool Accepts(Request request);
}

public sealed class Limit(int maximum) : IRule
{
    public bool Accepts(Request request) => request.Amount > 0 && request.Amount <= maximum;
}

public sealed class VerifiedOnly : IRule
{
    public bool Accepts(Request request) => request.Verified;
}

public sealed class Approval(params IRule[] rules)
{
    public bool Allows(Request request) =>
        rules.Length > 0 && rules.All(rule => rule.Accepts(request));
}
