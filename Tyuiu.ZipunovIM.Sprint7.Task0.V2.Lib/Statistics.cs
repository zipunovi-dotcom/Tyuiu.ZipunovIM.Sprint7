namespace Tyuiu.ZipunovIM.Sprint7.Task0.V2.Lib;

public class Statistics
{
    public int Count { get; private set; }
    public decimal Sum { get; private set; }
    public decimal Average { get; private set; }
    public decimal Min { get; private set; }
    public decimal Max { get; private set; }

    public static Statistics Calculate(List<decimal> values)
    {
        Statistics result = new Statistics();
        result.Count = values.Count;
        if (values.Count == 0)
            return result;

        result.Min = values[0];
        result.Max = values[0];
        foreach (decimal value in values)
        {
            result.Sum += value;
            if (value < result.Min) result.Min = value;
            if (value > result.Max) result.Max = value;
        }

        result.Average = result.Sum / result.Count;
        return result;
    }
}
