namespace Samples.DependencyInversion;

public static class Demo
{
    public static void Main()
    {
        var buffer = new ReminderBuffer();
        new RenewalPolicy(buffer).Check("C42", 3);
        Console.WriteLine($"Reminder: {buffer.Sent.Single()}");
    }
}

public interface IReminders
{
    void Send(string customerId);
}

public sealed class RenewalPolicy(IReminders reminders)
{
    public void Check(string customerId, int daysRemaining)
    {
        if (daysRemaining == 3)
            reminders.Send(customerId);
    }
}

public sealed class ReminderBuffer : IReminders
{
    public List<string> Sent { get; } = [];
    public void Send(string customerId) => Sent.Add(customerId);
}
