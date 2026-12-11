using Tyuiu.ZipunovIM.Sprint7.Task0.V2.Lib;

namespace Tyuiu.ZipunovIM.Sprint7.Task0.V2;

public partial class FormStores_ZIM : Form
{
    private string? filePath;
    private bool changed;
    private bool loading = true;

    public FormStores_ZIM()
    {
        InitializeComponent();
        string example = Path.Combine(AppContext.BaseDirectory, "Example.csv");
        try
        {
            FillTables(DataService.ReadCsv(example), null);
        }
        catch (Exception error)
        {
            FillTables(new StoreData(), null);
            ShowError(error.Message);
        }
    }

    private DataGridView ActiveGrid()
    {
        switch (tabsDirectories_ZIM.SelectedIndex)
        {
            case 1: return gridShops_ZIM;
            case 2: return gridSuppliers_ZIM;
            case 3: return gridDeliveries_ZIM;
            default: return gridOwners_ZIM;
        }
    }

    private void FillTables(StoreData data, string? path)
    {
        loading = true;
        FillRows(gridOwners_ZIM, data.Owners);
        FillRows(gridShops_ZIM, data.Shops);
        FillRows(gridSuppliers_ZIM, data.Suppliers);
        FillRows(gridDeliveries_ZIM, data.Deliveries);
        loading = false;
        filePath = path;
        changed = false;
        ChangeTab();
    }

    private void FillRows(DataGridView grid, List<string[]> rows)
    {
        grid.Rows.Clear();
        foreach (string[] row in rows)
            grid.Rows.Add(row);
    }

    private string[] ReadRow(DataGridViewRow row)
    {
        string[] values = new string[row.Cells.Count];
        for (int i = 0; i < values.Length; i++)
            values[i] = row.Cells[i].Value?.ToString()?.Trim() ?? "";
        return values;
    }

    private void CopyRows(DataGridView grid, List<string[]> rows)
    {
        foreach (DataGridViewRow row in grid.Rows)
            rows.Add(ReadRow(row));
    }

    private void SetChanged()
    {
        changed = true;
        UpdateStatus();
    }

    private void UpdateStatus()
    {
        string name = "Новый файл";
        if (filePath != null)
            name = Path.GetFileName(filePath);
        Text = "Сеть магазинов — " + name;
        if (changed)
            Text += " *";

        DataGridView grid = ActiveGrid();
        int visible = grid.Rows.GetRowCount(DataGridViewElementStates.Visible);
        labelStatus_ZIM.Text = $"Показано строк: {visible} из {grid.Rows.Count}";
    }

    private void NewFile()
    {
        if (ConfirmClose())
            FillTables(new StoreData(), null);
    }

    private void OpenFile()
    {
        if (!ConfirmClose())
            return;

        using OpenFileDialog dialogOpenCsv_ZIM = new OpenFileDialog
        {
            Filter = "Файлы CSV (*.csv)|*.csv", Title = "Открыть файл сети магазинов"
        };
        if (dialogOpenCsv_ZIM.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            StoreData data = DataService.ReadCsv(dialogOpenCsv_ZIM.FileName);
            FillTables(data, dialogOpenCsv_ZIM.FileName);
        }
        catch (Exception error)
        {
            ShowError(error.Message);
        }
    }

    private bool SaveFile(bool choosePath = false)
    {
        ActiveGrid().EndEdit();
        StoreData data = new StoreData();
        CopyRows(gridOwners_ZIM, data.Owners);
        CopyRows(gridShops_ZIM, data.Shops);
        CopyRows(gridSuppliers_ZIM, data.Suppliers);
        CopyRows(gridDeliveries_ZIM, data.Deliveries);

        string error = DataService.Validate(data);
        if (error != "")
        {
            ShowError(error);
            return false;
        }

        string? path = filePath;
        if (path == null || choosePath)
        {
            using SaveFileDialog dialogSaveCsv_ZIM = new SaveFileDialog
            {
                Filter = "Файлы CSV (*.csv)|*.csv", Title = "Сохранить данные сети магазинов",
                FileName = Path.GetFileName(path) ?? "Shops.csv", DefaultExt = "csv"
            };
            if (dialogSaveCsv_ZIM.ShowDialog(this) != DialogResult.OK)
                return false;
            path = dialogSaveCsv_ZIM.FileName;
        }

        try
        {
            DataService.SaveCsv(path, data);
            filePath = path;
            changed = false;
            UpdateStatus();
            return true;
        }
        catch (Exception saveError)
        {
            ShowError(saveError.Message);
            return false;
        }
    }

    private bool ConfirmClose()
    {
        ActiveGrid().EndEdit();
        if (!changed)
            return true;

        DialogResult answer = MessageBox.Show(this, "Сохранить изменения в таблицах?",
            "Несохранённые изменения", MessageBoxButtons.YesNoCancel,
            MessageBoxIcon.Question, MessageBoxDefaultButton.Button3);

        if (answer == DialogResult.Yes)
            return SaveFile();
        return answer == DialogResult.No;
    }

    private void AddRow()
    {
        DataGridView grid = ActiveGrid();
        grid.EndEdit();
        ResetFilters();

        // Ищем первый свободный номер начиная с 1.
        HashSet<int> numbers = new HashSet<int>();
        foreach (DataGridViewRow row in grid.Rows)
        {
            if (DataService.TryReadNumber(ReadRow(row)[0], out int used))
                numbers.Add(used);
        }
        int number = 1;
        while (numbers.Contains(number))
            number++;

        int index = grid.Rows.Add(number.ToString());
        grid.CurrentCell = grid.Rows[index].Cells[1];
        grid.Focus();
        grid.BeginEdit(true);
        SetChanged();
    }

    private void DeleteRow()
    {
        DataGridView grid = ActiveGrid();
        grid.EndEdit();
        DataGridViewRow? row = grid.CurrentRow;
        if (row == null)
        {
            ShowError("Выберите строку в таблице.");
            return;
        }

        DialogResult answer = MessageBox.Show(this, "Удалить выбранную строку?", "Удаление записи",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (answer == DialogResult.Yes)
        {
            grid.Rows.Remove(row);
            SetChanged();
        }
    }

    private void CompareCells(object? sender, DataGridViewSortCompareEventArgs e)
    {
        if (Equals(e.Column.Tag, true) &&
            DataService.TryReadMoney(e.CellValue1?.ToString() ?? "", out decimal first) &&
            DataService.TryReadMoney(e.CellValue2?.ToString() ?? "", out decimal second))
        {
            e.SortResult = first.CompareTo(second);
            e.Handled = true;
        }
    }

    private void ChangeTab()
    {
        DataGridView grid = ActiveGrid();
        if (grid == gridOwners_ZIM)
            labelFilter_ZIM.Text = "Капитал от, ₽";
        else if (grid == gridShops_ZIM)
            labelFilter_ZIM.Text = "№ владельца";
        else if (grid == gridSuppliers_ZIM)
            labelFilter_ZIM.Text = "Поставок от";
        else
            labelFilter_ZIM.Text = "Стоимость от, ₽";

        textBoxFilter_ZIM.AccessibleName = labelFilter_ZIM.Text;
        toolTipMain_ZIM.SetToolTip(textBoxFilter_ZIM, labelFilter_ZIM.Text + " (оставьте пустым для показа всех строк)");
        ResetFilters();
    }

    private void ResetFilters()
    {
        textBoxSearch_ZIM.Clear();
        textBoxFilter_ZIM.Clear();
        ApplyFilters();
    }

    private void ApplyFilters()
    {
        DataGridView grid = ActiveGrid();
        grid.EndEdit();
        string search = textBoxSearch_ZIM.Text.Trim();
        string filter = textBoxFilter_ZIM.Text.Trim();
        decimal amount = 0;
        int ownerNumber = 0;
        if (filter != "")
        {
            if (grid == gridShops_ZIM)
            {
                if (!DataService.TryReadNumber(filter, out ownerNumber))
                {
                    ShowError("Введите положительный номер владельца.");
                    return;
                }
            }
            else if (!DataService.TryReadMoney(filter, out amount) ||
                     (grid == gridSuppliers_ZIM && amount != decimal.Truncate(amount)))
            {
                ShowError("Введите неотрицательное число. Для количества поставок используйте целое число.");
                return;
            }
        }

        grid.CurrentCell = null;
        foreach (DataGridViewRow row in grid.Rows)
        {
            string[] values = ReadRow(row);
            bool show = DataService.ContainsText(values, search);
            if (show && filter != "")
            {
                if (grid == gridShops_ZIM)
                    show = DataService.TryReadNumber(values[4], out int number) && number == ownerNumber;
                else if (grid == gridSuppliers_ZIM)
                    show = CountDeliveries(values[0], 1) >= amount;
                else
                {
                    int column = grid == gridOwners_ZIM ? 4 : 3;
                    show = DataService.TryReadMoney(values[column], out decimal value) && value >= amount;
                }
            }
            row.Visible = show;
        }

        UpdateStatus();
    }

    private int CountDeliveries(string text, int column)
    {
        if (!DataService.TryReadNumber(text, out int number))
            return 0;

        int count = 0;
        foreach (DataGridViewRow row in gridDeliveries_ZIM.Rows)
        {
            string value = row.Cells[column].Value?.ToString() ?? "";
            if (DataService.TryReadNumber(value, out int link) && link == number)
                count++;
        }
        return count;
    }

    private void ShowStatistics()
    {
        DataGridView grid = ActiveGrid();
        grid.EndEdit();
        List<string> labels = new List<string>();
        List<decimal> values = new List<decimal>();
        string heading = "Количество поставок";
        if (grid == gridOwners_ZIM)
            heading = "Капитал владельцев, ₽";
        if (grid == gridDeliveries_ZIM)
            heading = "Стоимость поставок, ₽";

        foreach (DataGridViewRow row in grid.Rows)
        {
            if (!row.Visible)
                continue;

            string[] cells = ReadRow(row);
            string label = "№ " + cells[0];
            decimal value;
            if (grid == gridShops_ZIM || grid == gridSuppliers_ZIM)
            {
                label += " " + cells[1];
                int column = grid == gridShops_ZIM ? 2 : 1;
                value = CountDeliveries(cells[0], column);
            }
            else
            {
                int column = grid == gridOwners_ZIM ? 4 : 3;
                if (grid == gridOwners_ZIM)
                    label += " " + cells[1];

                if (!DataService.TryReadMoney(cells[column], out value))
                {
                    ShowError($"В строке {label} проверьте сумму.");
                    return;
                }
            }

            labels.Add(label);
            values.Add(value);
        }

        try
        {
            using FormStatistics_ZIM formStatistics_ZIM = new FormStatistics_ZIM(heading, labels, values);
            formStatistics_ZIM.ShowDialog(this);
        }
        catch (OverflowException)
        {
            ShowError("Сумма значений слишком велика для расчёта.");
        }
    }

    private void ShowGuide()
    {
        MessageBox.Show(this,
            "1. Выберите вкладку. Нажмите «Добавить», заполните строку. Для правки дважды щёлкните по ячейке.\n\n" +
            "2. Присвойте каждой записи свой номер. В таблице магазинов укажите номер владельца, " +
            "а в поставках — номера поставщика и магазина.\n\n" +
            "3. Для сортировки щёлкните по заголовку столбца. Введите текст поиска или значение фильтра " +
            "и нажмите «Применить». Кнопка «Сбросить» покажет все строки.\n\n" +
            "4. Нажмите «Статистика», чтобы посмотреть расчёты и диаграмму для видимых строк.\n\n" +
            "5. Сохраните изменения в CSV (Ctrl+S). Сохранённый файл можно открыть через «Файл» → «Открыть».",
            "Руководство пользователя", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ShowAbout()
    {
        MessageBox.Show(this, "Сеть магазинов\nСпринт 7, вариант 2\nАвтор: Зипунов И. М.\nC#, Windows Forms, .NET 8",
            "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ShowError(string message)
    {
        MessageBox.Show(this, message, "Сеть магазинов", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
