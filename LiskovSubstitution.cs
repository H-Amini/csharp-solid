namespace Samples.LiskovSubstitution;

public static class Demo
{
    public static void Main()
    {
        IStock stock = new IndexedStock(new Dictionary<string, int> { ["A"] = 4 });
        Console.WriteLine($"Missing stock: {stock.Quantity("B")}");
    }
}

public interface IStock
{
    // Keys are case-sensitive. Unknown keys have zero stock.
    int Quantity(string sku);
}

public sealed class IndexedStock(IReadOnlyDictionary<string, int> items) : IStock
{
    private readonly Dictionary<string, int> _items = new(items, StringComparer.Ordinal);
    public int Quantity(string sku) => _items.GetValueOrDefault(sku);
}

public sealed class ListedStock(IReadOnlyDictionary<string, int> items) : IStock
{
    private readonly KeyValuePair<string, int>[] _items = items.ToArray();
    public int Quantity(string sku) => _items.FirstOrDefault(item => item.Key == sku).Value;
}
