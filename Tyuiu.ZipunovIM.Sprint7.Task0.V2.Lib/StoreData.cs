namespace Tyuiu.ZipunovIM.Sprint7.Task0.V2.Lib;

// Каждая строка хранит значения в том же порядке, что и столбцы таблицы.
public class StoreData
{
    public List<string[]> Owners { get; } = new List<string[]>();
    public List<string[]> Shops { get; } = new List<string[]>();
    public List<string[]> Suppliers { get; } = new List<string[]>();
    public List<string[]> Deliveries { get; } = new List<string[]>();
}
