using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Controls;

internal sealed class HomePageControl : UserControl
{
    private readonly TableLayoutPanel _content = new();

    public event EventHandler? CatalogRequested;
    public event EventHandler? AboutRequested;

    public HomePageControl()
    {
        AutoScroll = true;
        Dock = DockStyle.Fill;
        Padding = new Padding(0, 4, 0, 0);
        BuildLayout();
        Resize += (_, _) => UpdateContentWidth();
    }

    private void BuildLayout()
    {
        _content.AutoSize = false;
        _content.ColumnCount = 1;
        _content.Dock = DockStyle.Top;
        _content.Height = 790;
        _content.RowCount = 5;
        _content.RowStyles.Add(new RowStyle(SizeType.Absolute, 238));
        _content.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        _content.RowStyles.Add(new RowStyle(SizeType.Absolute, 252));
        _content.RowStyles.Add(new RowStyle(SizeType.Absolute, 102));
        _content.RowStyles.Add(new RowStyle(SizeType.Absolute, 136));

        _content.Controls.Add(BuildHero(), 0, 0);
        _content.Controls.Add(BuildSectionHeading(), 0, 1);
        _content.Controls.Add(BuildDirections(), 0, 2);
        _content.Controls.Add(BuildDeliveryBand(), 0, 3);
        _content.Controls.Add(BuildAboutBand(), 0, 4);
        Controls.Add(_content);
        UpdateContentWidth();
    }

    private Control BuildHero()
    {
        var panel = new Panel
        {
            BorderStyle = BorderStyle.FixedSingle,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 10),
            Tag = "home-hero"
        };

        var layout = new TableLayoutPanel
        {
            BackColor = Color.Transparent,
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            Padding = new Padding(24, 18, 18, 18)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));

        var copy = new TableLayoutPanel
        {
            BackColor = Color.Transparent,
            Dock = DockStyle.Fill,
            RowCount = 4
        };
        copy.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        copy.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        copy.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        copy.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        var logo = new BrandLogoControl
        {
            Dock = DockStyle.Fill,
            Tag = "brand-logo"
        };
        copy.Controls.Add(logo, 0, 0);
        copy.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Point),
            Tag = "hero-title",
            Text = "Оборудование для комплексной безопасности",
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 1);
        copy.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
            Tag = "hero-text",
            Text =
                "Досмотровые системы, интроскопы и детекторы для транспорта, " +
                "стратегических объектов и контрольно-пропускных пунктов.",
            TextAlign = ContentAlignment.TopLeft
        }, 0, 2);

        var actions = new TableLayoutPanel
        {
            BackColor = Color.Transparent,
            ColumnCount = 2,
            Dock = DockStyle.Left,
            Margin = new Padding(0),
            Width = 380
        };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));

        var catalogButton = Ui.Button("Перейти в каталог");
        catalogButton.Margin = new Padding(0, 0, 4, 0);
        catalogButton.Click += (_, _) => CatalogRequested?.Invoke(this, EventArgs.Empty);
        actions.Controls.Add(catalogButton, 0, 0);

        var aboutButton = Ui.Button("О компании");
        aboutButton.Margin = new Padding(4, 0, 0, 0);
        aboutButton.Click += (_, _) => AboutRequested?.Invoke(this, EventArgs.Empty);
        actions.Controls.Add(aboutButton, 1, 0);
        copy.Controls.Add(actions, 0, 3);

        layout.Controls.Add(copy, 0, 0);
        layout.Controls.Add(Picture("portal-auto.jpg"), 1, 0);
        panel.Controls.Add(layout);
        return panel;
    }

    private static Control BuildSectionHeading()
    {
        return new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point),
            Tag = "header",
            Text = "Основные направления",
            TextAlign = ContentAlignment.MiddleLeft
        };
    }

    private Control BuildDirections()
    {
        var panel = new TableLayoutPanel
        {
            ColumnCount = 3,
            Dock = DockStyle.Fill
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));

        panel.Controls.Add(DirectionCard(
            "ts-scan-6040.jpg",
            "Интроскопы",
            "Рентгенотелевизионные установки для контроля багажа, посылок и ручной клади."), 0, 0);
        panel.Controls.Add(DirectionCard(
            "kalan-2m.jpg",
            "Металлодетекторы",
            "Оборудование для организации безопасного прохода посетителей и персонала."), 1, 0);
        panel.Controls.Add(DirectionCard(
            "m-ion.jpg",
            "Детекторы веществ",
            "Портативные решения для быстрого выявления следовых количеств опасных веществ."), 2, 0);
        return panel;
    }

    private Control DirectionCard(string image, string title, string description)
    {
        var card = new Panel
        {
            BorderStyle = BorderStyle.FixedSingle,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 12, 10),
            Padding = new Padding(12),
            Tag = "home-card"
        };

        var layout = new TableLayoutPanel
        {
            BackColor = Color.Transparent,
            Dock = DockStyle.Fill,
            RowCount = 4
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        layout.Controls.Add(Picture(image), 0, 0);
        layout.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point),
            Tag = "gold",
            Text = title,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 1);
        layout.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8.8F, FontStyle.Regular, GraphicsUnit.Point),
            Tag = "muted",
            Text = description,
            TextAlign = ContentAlignment.TopLeft
        }, 0, 2);

        var button = Ui.Button("Смотреть товары", ButtonKind.Secondary);
        button.Click += (_, _) => CatalogRequested?.Invoke(this, EventArgs.Empty);
        layout.Controls.Add(button, 0, 3);
        card.Controls.Add(layout);
        return card;
    }

    private static Control BuildDeliveryBand()
    {
        var panel = new Panel
        {
            BorderStyle = BorderStyle.FixedSingle,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 4, 0, 10),
            Padding = new Padding(18, 10, 18, 10),
            Tag = "home-band"
        };

        var layout = new TableLayoutPanel
        {
            BackColor = Color.Transparent,
            ColumnCount = 2,
            Dock = DockStyle.Fill
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        layout.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point),
            Tag = "gold",
            Text = "Доставка оборудования по всей России",
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        layout.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point),
            Tag = "muted",
            Text = "Адрес указывается при оформлении. Стоимость доставки уточняется менеджером по телефону.",
            TextAlign = ContentAlignment.MiddleLeft
        }, 1, 0);
        panel.Controls.Add(layout);
        return panel;
    }

    private Control BuildAboutBand()
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18, 10, 18, 8),
            Tag = "home-card"
        };
        var layout = new TableLayoutPanel
        {
            BackColor = Color.Transparent,
            ColumnCount = 2,
            Dock = DockStyle.Fill
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
        layout.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point),
            Text =
                "Компания развивает решения для обеспечения безопасности на транспорте, " +
                "стратегических объектах и КПП. В приложении можно изучить оборудование, " +
                "собрать заказ и выбрать доставку.",
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        var button = Ui.Button("Подробнее о нас", ButtonKind.Secondary);
        button.Anchor = AnchorStyles.Right;
        button.Dock = DockStyle.None;
        button.Size = new Size(170, 38);
        button.Click += (_, _) => AboutRequested?.Invoke(this, EventArgs.Empty);
        layout.Controls.Add(button, 1, 0);
        panel.Controls.Add(layout);
        return panel;
    }

    private static PictureBox Picture(string image)
    {
        return new PictureBox
        {
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Dock = DockStyle.Fill,
            Image = ProductImages.Load(image),
            SizeMode = PictureBoxSizeMode.Zoom
        };
    }

    private void UpdateContentWidth()
    {
        _content.Width = Math.Max(760, ClientSize.Width - Padding.Horizontal - 4);
    }
}
