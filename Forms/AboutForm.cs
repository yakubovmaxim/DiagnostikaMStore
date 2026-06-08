using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Forms;

internal sealed class AboutForm : Form
{
    public AboutForm()
    {
        Ui.ConfigureForm(this, "О нас", 760, 560);
        BuildLayout();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Padding = new Padding(28),
            RowCount = 7
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

        root.Controls.Add(Ui.Header("О компании"), 0, 0);
        root.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point),
            Tag = "gold",
            Text = "Диагностика-М: оборудование для комплексной безопасности",
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 1);

        root.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point),
            Text =
                "Компания разрабатывает, производит и поставляет современное оборудование " +
                "для обеспечения безопасности на транспорте, стратегических объектах и " +
                "контрольно-пропускных пунктах учреждений.\r\n\r\n" +
                "В каталоге представлены поисково-досмотровые системы, интроскопы, " +
                "металлодетекторы и комплексы для выявления потенциальных угроз. " +
                "Оборудование применяется для досмотра багажа, посылок, транспорта и " +
                "организации контроля на объектах.\r\n\r\n" +
                "Доставка оборудования выполняется по всей России. Стоимость доставки " +
                "уточняется менеджером по телефону после оформления заказа.",
            TextAlign = ContentAlignment.TopLeft
        }, 0, 2);

        root.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point),
            Tag = "header",
            Text = "Связаться с нами",
            TextAlign = ContentAlignment.BottomLeft
        }, 0, 3);

        root.Controls.Add(Contact("Телефон:", "8 916 514-29-26"), 0, 4);
        root.Controls.Add(Contact("Email:", "maxfox2468100@gmail.com"), 0, 5);

        var backButton = Ui.BackButton();
        backButton.Click += (_, _) => Close();
        root.Controls.Add(backButton, 0, 6);
        CancelButton = backButton;

        Controls.Add(root);
    }

    private static Control Contact(string caption, string value)
    {
        var panel = new TableLayoutPanel
        {
            ColumnCount = 2,
            Dock = DockStyle.Fill
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
            Tag = "muted",
            Text = caption,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        panel.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point),
            Text = value,
            TextAlign = ContentAlignment.MiddleLeft
        }, 1, 0);
        return panel;
    }
}
