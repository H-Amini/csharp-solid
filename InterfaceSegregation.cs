namespace Samples.InterfaceSegregation;

public static class Demo
{
    public static void Main()
    {
        var tickets = new Tickets();
        tickets.Add("Payment delayed");
        Console.WriteLine(Dashboard.Render(tickets));
    }
}

public interface ITicketCount { int Count { get; } }
public interface ITicketIntake { void Add(string subject); }

public sealed class Tickets : ITicketCount, ITicketIntake
{
    private readonly List<string> _subjects = [];
    public int Count => _subjects.Count;
    public void Add(string subject) => _subjects.Add(subject);
}

public sealed record Snapshot(int Count) : ITicketCount;

public static class Dashboard
{
    public static string Render(ITicketCount source) => $"Open: {source.Count}";
}
