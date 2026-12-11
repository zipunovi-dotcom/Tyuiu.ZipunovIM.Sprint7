using Tyuiu.ZipunovIM.Sprint7.Task0.V2.Lib;

namespace Tyuiu.ZipunovIM.Sprint7.Task0.V2;

public class FormStatistics_ZIM : Form
{
    private readonly List<string> labels;
    private readonly List<decimal> values;
    private readonly Statistics statistics;

    public FormStatistics_ZIM(string title, List<string> labels, List<decimal> values)
    {
        this.labels = labels;
        this.values = values;
        statistics = Statistics.Calculate(values);

        Name = "FormStatistics_ZIM";
        Text = "Статистика — " + title;
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Font;
        MinimumSize = new Size(600, 310);
        ClientSize = new Size(780, 440);

        Label labelSummary_ZIM = new Label
        {
            Name = "labelSummary_ZIM", Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(12),
            Text = $"Количество: {statistics.Count}    Сумма: {statistics.Sum:N2}\n" +
                   $"Среднее: {statistics.Average:N2}    Минимум: {statistics.Min:N2}    Максимум: {statistics.Max:N2}"
        };
        if (values.Count == 0)
            labelSummary_ZIM.Text = "Нет строк для расчёта.";

        Panel panelScroll_ZIM = new Panel
        {
            Name = "panelScroll_ZIM", Dock = DockStyle.Fill, AutoScroll = true,
            BackColor = SystemColors.Window
        };
        PictureBox pictureBoxChart_ZIM = new PictureBox
        {
            Name = "pictureBoxChart_ZIM", Dock = DockStyle.Top, Height = Math.Max(40, values.Count * 32 + 16)
        };
        pictureBoxChart_ZIM.Paint += DrawChart;
        pictureBoxChart_ZIM.Resize += (sender, e) => pictureBoxChart_ZIM.Invalidate();
        panelScroll_ZIM.Controls.Add(pictureBoxChart_ZIM);

        Button buttonClose_ZIM = new Button
        {
            Name = "buttonClose_ZIM", Text = "Закрыть", Dock = DockStyle.Bottom,
            Height = 32, DialogResult = DialogResult.OK
        };
        CancelButton = buttonClose_ZIM;
        Controls.Add(panelScroll_ZIM);
        Controls.Add(buttonClose_ZIM);
        Controls.Add(labelSummary_ZIM);
    }

    private void DrawChart(object? sender, PaintEventArgs e)
    {
        PictureBox chart = (PictureBox)sender!;
        int labelWidth = chart.ClientSize.Width / 3;
        int valueWidth = 105;
        int maxBarWidth = Math.Max(0, chart.ClientSize.Width - labelWidth - valueWidth - 24);

        for (int i = 0; i < values.Count; i++)
        {
            int y = 8 + i * 32;
            TextRenderer.DrawText(e.Graphics, labels[i], Font, new Rectangle(8, y, labelWidth - 8, 24),
                SystemColors.WindowText, TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine |
                TextFormatFlags.VerticalCenter);

            int barWidth = 0;
            if (statistics.Max > 0)
                barWidth = (int)(values[i] / statistics.Max * maxBarWidth);

            e.Graphics.FillRectangle(Brushes.SteelBlue, labelWidth + 4, y + 4, barWidth, 16);
            TextRenderer.DrawText(e.Graphics, values[i].ToString("#,0.##"), Font,
                new Rectangle(labelWidth + maxBarWidth + 12, y, valueWidth, 24), SystemColors.WindowText,
                TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
        }
    }
}
