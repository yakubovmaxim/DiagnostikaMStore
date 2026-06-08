using DiagnostikaMStore.Controls;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Forms;

internal sealed class ApplicationInfoForm : Form
{
    public ApplicationInfoForm()
    {
        Ui.ConfigureForm(this, "О приложении", 780, 620);
        BuildLayout();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Padding = new Padding(28),
            RowCount = 8
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 132));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

        root.Controls.Add(new BrandLogoControl
        {
            Dock = DockStyle.Left,
            Width = 260,
            Tag = "brand-logo"
        }, 0, 0);
        root.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point),
            Tag = "header",
            Text = "Информационная система интернет-магазина",
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 1);

        root.Controls.Add(Section(
            "О приложении",
            "Desktop-приложение предназначено для просмотра каталога антитеррористического " +
            "оборудования, формирования корзины и оформления заказов с доставкой по России.\r\n" +
            "Административный интерфейс позволяет управлять товарами, пользователями и заказами."), 0, 2);

        root.Controls.Add(Section(
            "Минимальные требования",
            "Операционная система: Windows 10 или новее\r\n" +
            "Процессор: 2 ядра, частота от 1.8 ГГц\r\n" +
            "Оперативная память: от 4 ГБ\r\n" +
            "Свободное место: от 250 МБ\r\n" +
            "База данных: SQL Server Express"), 0, 3);

        root.Controls.Add(Section(
            "Технологии",
            "C# • Windows Forms • .NET 8 • SQL Server Express • BCrypt\r\n" +
            "Пароли пользователей хранятся в виде защищённых хэшей."), 0, 4);

        root.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point),
            Tag = "muted",
            Text =
                "Версия: 1.0.0\r\n" +
                "Год выпуска: 2026\r\n" +
                "Режим работы: локальное Desktop-приложение с подключением к базе данных",
            TextAlign = ContentAlignment.BottomLeft
        }, 0, 5);

        root.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point),
            Tag = "muted",
            Text = "Разработано для дипломного проекта ООО «Диагностика-М»",
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 6);

        var closeButton = Ui.BackButton("Закрыть");
        closeButton.Click += (_, _) => Close();
        root.Controls.Add(closeButton, 0, 7);
        CancelButton = closeButton;
        Controls.Add(root);
    }

    private static Control Section(string title, string text)
    {
        var panel = new Panel
        {
            BorderStyle = BorderStyle.FixedSingle,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 4, 0, 4),
            Padding = new Padding(14, 8, 14, 8),
            Tag = "surface-card"
        };
        var layout = new TableLayoutPanel
        {
            BackColor = Color.Transparent,
            Dock = DockStyle.Fill,
            RowCount = 2
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point),
            Tag = "gold",
            Text = title,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        layout.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point),
            Text = text,
            TextAlign = ContentAlignment.TopLeft
        }, 0, 1);
        panel.Controls.Add(layout);
        return panel;
    }
}
