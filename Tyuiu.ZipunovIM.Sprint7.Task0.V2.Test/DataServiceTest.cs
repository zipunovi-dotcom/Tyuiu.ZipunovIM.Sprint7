using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.ZipunovIM.Sprint7.Task0.V2.Lib;

namespace Tyuiu.ZipunovIM.Sprint7.Task0.V2.Test;

[TestClass]
public class DataServiceTest
{
    private StoreData CreateData()
    {
        StoreData data = new StoreData();
        data.Owners.Add(new[] { "1", "Орлова Анна", "ул. Лесная; дом 4", "+7 000 100-00-01", "25000,50" });
        data.Shops.Add(new[] { "2", "Магазин \"У дома\"", "ул. Садовая, 6", "+7 000 200-00-01", "1" });
        data.Suppliers.Add(new[] { "3", "Кузнецов Сергей", "ул. Заводская, 7", "+7 000 300-00-01" });
        data.Deliveries.Add(new[] { "4", "3", "2", "178,25" });
        return data;
    }

    [TestMethod]
    public void SaveAndReadCsv_PreservesAllTables()
    {
        string path = Path.GetTempFileName();
        try
        {
            StoreData original = CreateData();
            DataService.SaveCsv(path, original);
            StoreData result = DataService.ReadCsv(path);

            CollectionAssert.AreEqual(original.Owners[0], result.Owners[0]);
            CollectionAssert.AreEqual(original.Shops[0], result.Shops[0]);
            CollectionAssert.AreEqual(original.Suppliers[0], result.Suppliers[0]);
            CollectionAssert.AreEqual(original.Deliveries[0], result.Deliveries[0]);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [TestMethod]
    public void Validate_RejectsRepeatedNumber()
    {
        StoreData data = CreateData();
        data.Owners.Add(new[] { "01", "Другое имя", "Адрес", "123", "100" });

        StringAssert.Contains(DataService.Validate(data), "повторяется");
    }

    [TestMethod]
    public void Validate_RejectsMissingShop()
    {
        StoreData data = CreateData();
        data.Shops.Clear();

        StringAssert.Contains(DataService.Validate(data), "существующего магазина");
    }

    [TestMethod]
    public void SaveCsv_WithInvalidData_KeepsPreviousFile()
    {
        string path = Path.GetTempFileName();
        try
        {
            StoreData data = CreateData();
            DataService.SaveCsv(path, data);
            data.Shops[0][4] = "99";

            Assert.ThrowsException<InvalidDataException>(() => DataService.SaveCsv(path, data));
            Assert.AreEqual("1", DataService.ReadCsv(path).Shops[0][4]);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [TestMethod]
    public void ContainsText_IgnoresCase()
    {
        string[] row = CreateData().Owners[0];
        Assert.IsTrue(DataService.ContainsText(row, "ОРЛОВА"));
        Assert.IsFalse(DataService.ContainsText(row, "Соколов"));
    }

    [TestMethod]
    public void TryReadMoney_AcceptsCommaAndDot()
    {
        Assert.IsTrue(DataService.TryReadMoney("58,25", out decimal withComma));
        Assert.IsTrue(DataService.TryReadMoney("58.25", out decimal withDot));
        Assert.AreEqual(58.25m, withComma);
        Assert.AreEqual(withComma, withDot);
        Assert.IsFalse(DataService.TryReadMoney("-1", out _));
    }
}
