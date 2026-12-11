namespace Tyuiu.ZipunovIM.Sprint7.Task0.V2;

public partial class FormStores_ZIM
{
    private readonly MenuStrip menuMain_ZIM = new MenuStrip();
    private readonly ToolStrip toolBar_ZIM = new ToolStrip();
    private readonly ToolTip toolTipMain_ZIM = new ToolTip();
    private readonly TabControl tabsDirectories_ZIM = new TabControl();
    private readonly TextBox textBoxSearch_ZIM = new TextBox();
    private readonly TextBox textBoxFilter_ZIM = new TextBox();
    private readonly Label labelFilter_ZIM = new Label();
    private readonly ToolStripStatusLabel labelStatus_ZIM = new ToolStripStatusLabel();
    private readonly DataGridView gridOwners_ZIM = new DataGridView();
    private readonly DataGridView gridShops_ZIM = new DataGridView();
    private readonly DataGridView gridSuppliers_ZIM = new DataGridView();
    private readonly DataGridView gridDeliveries_ZIM = new DataGridView();

    private void InitializeComponent()
    {
        SuspendLayout();
        Name = "FormStores_ZIM";
        Text = "Сеть магазинов";
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Font;
        MinimumSize = new Size(810, 460);
        ClientSize = new Size(1000, 620);

        menuMain_ZIM.Name = "menuMain_ZIM";
        ToolStripMenuItem menuFile_ZIM = new ToolStripMenuItem("Файл") { Name = "menuFile_ZIM" };
        AddMenu(menuFile_ZIM, "menuNew_ZIM", "Новый", NewFile, Keys.Control | Keys.N);
        AddMenu(menuFile_ZIM, "menuOpen_ZIM", "Открыть…", OpenFile, Keys.Control | Keys.O);
        AddMenu(menuFile_ZIM, "menuSave_ZIM", "Сохранить", () => SaveFile(), Keys.Control | Keys.S);
        AddMenu(menuFile_ZIM, "menuSaveAs_ZIM", "Сохранить как…", () => SaveFile(true));
        AddMenu(menuFile_ZIM, "menuExit_ZIM", "Выход", Close);

        ToolStripMenuItem menuHelp_ZIM = new ToolStripMenuItem("Справка") { Name = "menuHelp_ZIM" };
        AddMenu(menuHelp_ZIM, "menuGuide_ZIM", "Руководство пользователя", ShowGuide, Keys.F1);
        AddMenu(menuHelp_ZIM, "menuAbout_ZIM", "О программе", ShowAbout);
        menuMain_ZIM.Items.Add(menuFile_ZIM);
        menuMain_ZIM.Items.Add(menuHelp_ZIM);
        MainMenuStrip = menuMain_ZIM;

        toolBar_ZIM.Name = "toolBar_ZIM";
        toolBar_ZIM.GripStyle = ToolStripGripStyle.Hidden;
        toolBar_ZIM.Padding = new Padding(6, 3, 6, 3);
        AddTool("toolOpen_ZIM", "Открыть", "Открыть CSV-файл (Ctrl+O)", OpenFile);
        AddTool("toolSave_ZIM", "Сохранить", "Сохранить данные в CSV (Ctrl+S)", () => SaveFile());
        AddTool("toolAddRow_ZIM", "Добавить", "Добавить строку на текущей вкладке", AddRow);
        AddTool("toolDeleteRow_ZIM", "Удалить", "Удалить выделенную строку", DeleteRow);
        AddTool("toolStatistics_ZIM", "Статистика", "Показать статистику и диаграмму для видимых строк", ShowStatistics);

        FlowLayoutPanel panelSearch_ZIM = new FlowLayoutPanel
        {
            Name = "panelSearch_ZIM",
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = false,
            Padding = new Padding(0, 3, 0, 3)
        };
        Label labelSearch_ZIM = new Label
        {
            Name = "labelSearch_ZIM", Text = "Поиск", AutoSize = true, Margin = new Padding(3, 8, 3, 0)
        };
        textBoxSearch_ZIM.Name = "textBoxSearch_ZIM";
        textBoxSearch_ZIM.AccessibleName = "Поиск";
        textBoxSearch_ZIM.Width = 210;
        toolTipMain_ZIM.SetToolTip(textBoxSearch_ZIM, "Введите часть номера, имени или другого значения");
        labelFilter_ZIM.Name = "labelFilter_ZIM";
        labelFilter_ZIM.AutoSize = true;
        labelFilter_ZIM.Margin = new Padding(12, 8, 3, 0);
        textBoxFilter_ZIM.Name = "textBoxFilter_ZIM";
        textBoxFilter_ZIM.Width = 105;
        Button buttonApply_ZIM = new Button { Name = "buttonApply_ZIM", Text = "Применить", AutoSize = true };
        Button buttonReset_ZIM = new Button { Name = "buttonReset_ZIM", Text = "Сбросить", AutoSize = true };
        buttonApply_ZIM.Click += (sender, e) => ApplyFilters();
        buttonReset_ZIM.Click += (sender, e) => ResetFilters();
        toolTipMain_ZIM.SetToolTip(buttonApply_ZIM, "Применить поиск и фильтр к текущей таблице");
        toolTipMain_ZIM.SetToolTip(buttonReset_ZIM, "Показать все строки текущей таблицы");
        panelSearch_ZIM.Controls.AddRange(new Control[]
        {
            labelSearch_ZIM, textBoxSearch_ZIM, labelFilter_ZIM, textBoxFilter_ZIM, buttonApply_ZIM, buttonReset_ZIM
        });

        tabsDirectories_ZIM.Name = "tabsDirectories_ZIM";
        tabsDirectories_ZIM.Dock = DockStyle.Fill;
        AddTab("Owners", "Владельцы", gridOwners_ZIM);
        AddColumn(gridOwners_ZIM, "OwnerNumber", "№", true, 55);
        AddContactColumns(gridOwners_ZIM, "Owner", "ФИО");
        AddColumn(gridOwners_ZIM, "OwnerCapital", "Капитал, ₽", true, 105);
        AddTab("Shops", "Магазины", gridShops_ZIM);
        AddColumn(gridShops_ZIM, "ShopNumber", "№", true, 55);
        AddContactColumns(gridShops_ZIM, "Shop", "Название");
        AddColumn(gridShops_ZIM, "ShopOwnerNumber", "№ владельца", true, 105);
        AddTab("Suppliers", "Поставщики", gridSuppliers_ZIM);
        AddColumn(gridSuppliers_ZIM, "SupplierNumber", "№", true, 55);
        AddContactColumns(gridSuppliers_ZIM, "Supplier", "ФИО");
        AddTab("Deliveries", "Поставки", gridDeliveries_ZIM);
        AddColumn(gridDeliveries_ZIM, "DeliveryNumber", "№", true, 65);
        AddColumn(gridDeliveries_ZIM, "DeliverySupplier", "№ поставщика", true, 120);
        AddColumn(gridDeliveries_ZIM, "DeliveryShop", "№ магазина", true, 115);
        AddColumn(gridDeliveries_ZIM, "DeliveryCost", "Стоимость, ₽", true, 120);
        tabsDirectories_ZIM.SelectedIndexChanged += (sender, e) => ChangeTab();

        TableLayoutPanel panelMain_ZIM = new TableLayoutPanel
        {
            Name = "panelMain_ZIM", Dock = DockStyle.Fill, Padding = new Padding(8, 0, 8, 0),
            ColumnCount = 1, RowCount = 2
        };
        panelMain_ZIM.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panelMain_ZIM.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panelMain_ZIM.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panelMain_ZIM.Controls.Add(panelSearch_ZIM, 0, 0);
        panelMain_ZIM.Controls.Add(tabsDirectories_ZIM, 0, 1);

        StatusStrip statusMain_ZIM = new StatusStrip { Name = "statusMain_ZIM" };
        labelStatus_ZIM.Name = "labelStatus_ZIM";
        statusMain_ZIM.Items.Add(labelStatus_ZIM);

        Controls.Add(panelMain_ZIM);
        Controls.Add(statusMain_ZIM);
        Controls.Add(toolBar_ZIM);
        Controls.Add(menuMain_ZIM);
        AcceptButton = buttonApply_ZIM;
        FormClosing += (sender, e) => e.Cancel = !ConfirmClose();
        ResumeLayout(true);
    }

    private void AddMenu(ToolStripMenuItem menu, string name, string title, Action run, Keys shortcut = Keys.None)
    {
        ToolStripMenuItem item = new ToolStripMenuItem(title) { Name = name, ShortcutKeys = shortcut };
        item.Click += (sender, e) => run();
        menu.DropDownItems.Add(item);
    }

    private void AddTool(string name, string title, string tip, Action run)
    {
        ToolStripButton button = new ToolStripButton(title) { Name = name, ToolTipText = tip };
        button.Click += (sender, e) => run();
        toolBar_ZIM.Items.Add(button);
    }

    private void AddTab(string name, string title, DataGridView grid)
    {
        TabPage page = new TabPage(title) { Name = "tab" + name + "_ZIM", Padding = new Padding(5) };
        grid.Name = "grid" + name + "_ZIM";
        grid.Dock = DockStyle.Fill;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = SystemColors.Window;
        grid.RowHeadersVisible = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.CellValueChanged += (sender, e) => { if (!loading) SetChanged(); };
        grid.SortCompare += CompareCells;
        page.Controls.Add(grid);
        tabsDirectories_ZIM.TabPages.Add(page);
    }

    private void AddContactColumns(DataGridView grid, string name, string title)
    {
        AddColumn(grid, name + "Name", title, false, 150);
        AddColumn(grid, name + "Address", "Адрес", false, 165);
        AddColumn(grid, name + "Phone", "Телефон", false, 110);
    }

    private void AddColumn(DataGridView grid, string name, string title, bool numeric, int width)
    {
        DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn
        {
            Name = "column" + name + "_ZIM", HeaderText = title, MinimumWidth = width,
            FillWeight = width, Tag = numeric, SortMode = DataGridViewColumnSortMode.Automatic
        };
        if (numeric)
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        grid.Columns.Add(column);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            toolTipMain_ZIM.Dispose();
        base.Dispose(disposing);
    }
}
