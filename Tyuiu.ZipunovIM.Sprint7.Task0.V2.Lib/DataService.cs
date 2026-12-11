using System.Globalization;
using System.Text;
using Microsoft.VisualBasic.FileIO;

namespace Tyuiu.ZipunovIM.Sprint7.Task0.V2.Lib;

public static class DataService
{
    private const string Header =
        "Раздел;Номер;Название или ФИО;Адрес;Телефон;Капитал;Номер владельца;Номер поставщика;Номер магазина;Стоимость поставки";

    public static StoreData ReadCsv(string path)
    {
        StoreData data = new StoreData();
        using TextFieldParser parser = new TextFieldParser(path, Encoding.UTF8);
        parser.SetDelimiters(";");
        parser.HasFieldsEnclosedInQuotes = true;

        string[]? header = parser.ReadFields();
        if (header == null || string.Join(";", header) != Header)
        {
            throw new InvalidDataException("Выберите CSV-файл сети магазинов.");
        }

        while (!parser.EndOfData)
        {
            long line = parser.LineNumber;
            string[]? fields = parser.ReadFields();
            if (fields == null || fields.Length != 10)
            {
                throw new InvalidDataException($"В строке {line} должно быть 10 столбцов.");
            }

            switch (fields[0])
            {
                case "Владелец":
                    data.Owners.Add(new[] { fields[1], fields[2], fields[3], fields[4], fields[5] });
                    break;
                case "Магазин":
                    data.Shops.Add(new[] { fields[1], fields[2], fields[3], fields[4], fields[6] });
                    break;
                case "Поставщик":
                    data.Suppliers.Add(new[] { fields[1], fields[2], fields[3], fields[4] });
                    break;
                case "Поставка":
                    data.Deliveries.Add(new[] { fields[1], fields[7], fields[8], fields[9] });
                    break;
                default:
                    throw new InvalidDataException($"Неизвестный раздел в строке {line}.");
            }
        }

        string error = Validate(data);
        if (error != "")
        {
            throw new InvalidDataException(error);
        }

        return data;
    }

    public static void SaveCsv(string path, StoreData data)
    {
        string error = Validate(data);
        if (error != "")
        {
            throw new InvalidDataException(error);
        }

        List<string> lines = new List<string> { Header };
        AddLines(lines, data.Owners, "Владелец", 1, 2, 3, 4, 5);
        AddLines(lines, data.Shops, "Магазин", 1, 2, 3, 4, 6);
        AddLines(lines, data.Suppliers, "Поставщик", 1, 2, 3, 4);
        AddLines(lines, data.Deliveries, "Поставка", 1, 7, 8, 9);

        // Перезаписываем основной файл после того, как полностью записали временный.
        string temporaryPath = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllLines(temporaryPath, lines, new UTF8Encoding(true));
            File.Move(temporaryPath, path, true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    private static void AddLines(List<string> lines, List<string[]> rows, string section, params int[] columns)
    {
        foreach (string[] row in rows)
        {
            string?[] fields = new string?[10];
            fields[0] = section;
            for (int i = 0; i < columns.Length; i++)
            {
                // Удваиваем кавычки внутри значения по правилам CSV.
                fields[columns[i]] = "\"" + row[i].Replace("\"", "\"\"") + "\"";
            }
            lines.Add(string.Join(";", fields));
        }
    }

    public static string Validate(StoreData data)
    {
        string error = CheckRows(data.Owners, "Владельцы", 5);
        if (error != "") return error;
        error = CheckRows(data.Shops, "Магазины", 5);
        if (error != "") return error;
        error = CheckRows(data.Suppliers, "Поставщики", 4);
        if (error != "") return error;
        error = CheckRows(data.Deliveries, "Поставки", 4);
        if (error != "") return error;

        foreach (string[] owner in data.Owners)
        {
            if (!TryReadMoney(owner[4], out _))
                return $"Владелец № {owner[0]} — введите неотрицательный капитал.";
        }

        foreach (string[] shop in data.Shops)
        {
            if (!HasNumber(data.Owners, shop[4]))
                return $"Магазин № {shop[0]} — укажите номер существующего владельца.";
        }

        foreach (string[] delivery in data.Deliveries)
        {
            if (!HasNumber(data.Suppliers, delivery[1]))
                return $"Поставка № {delivery[0]} — укажите номер существующего поставщика.";
            if (!HasNumber(data.Shops, delivery[2]))
                return $"Поставка № {delivery[0]} — укажите номер существующего магазина.";
            if (!TryReadMoney(delivery[3], out _))
                return $"Поставка № {delivery[0]} — введите неотрицательную стоимость.";
        }

        return "";
    }

    private static string CheckRows(List<string[]> rows, string section, int columnCount)
    {
        HashSet<int> numbers = new HashSet<int>();
        for (int i = 0; i < rows.Count; i++)
        {
            string[] row = rows[i];
            if (row.Length != columnCount)
                return $"{section}, строка {i + 1} — неверное количество полей.";

            if (!TryReadNumber(row[0], out int number))
                return $"{section}, строка {i + 1} — номер должен быть целым положительным числом.";

            if (!numbers.Add(number))
                return $"{section} — номер {number} повторяется.";

            foreach (string cell in row)
            {
                if (string.IsNullOrWhiteSpace(cell))
                    return $"{section}, запись № {number} — заполните все поля.";
            }
        }
        return "";
    }

    private static bool HasNumber(List<string[]> rows, string text)
    {
        if (!TryReadNumber(text, out int number))
            return false;

        foreach (string[] row in rows)
        {
            if (int.Parse(row[0]) == number)
                return true;
        }

        return false;
    }

    public static bool TryReadNumber(string text, out int number)
    {
        return int.TryParse(text, out number) && number > 0;
    }

    public static bool TryReadMoney(string text, out decimal amount)
    {
        return decimal.TryParse(text.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint |
            NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out amount) && amount >= 0;
    }

    public static bool ContainsText(string[] row, string text)
    {
        foreach (string cell in row)
        {
            if (cell.Contains(text, StringComparison.CurrentCultureIgnoreCase))
                return true;
        }

        return false;
    }
}
