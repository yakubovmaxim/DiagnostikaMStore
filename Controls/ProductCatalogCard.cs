using DiagnostikaMStore.Models;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Controls;

internal sealed class ProductCatalogCard : Panel
{
    private readonly PictureBox _imageBox = new();
    private readonly Label _stockLabel = new();
    private readonly NumericUpDown _quantityBox = new();
    private readonly Button _addButton = Ui.Button("В корзину");
    private readonly Panel _selectionBar = new();

    public Product Product { get; }

    public event EventHandler? Selected;
    public event EventHandler<ProductQuantityEventArgs>? AddRequested;

    public ProductCatalogCard(Product product, int availableQuantity)
    {
        Product = product;
        BorderStyle = BorderStyle.FixedSingle;
        Cursor = Cursors.Hand;
        Margin = new Padding(6);
        Size = new Size(220, 330);
        Tag = "product-card";

        BuildLayout();
        SetAvailable(availableQuantity);
        WireSelection(this);
    }

    public void SetAvailable(int availableQuantity)
    {
        var available = Math.Max(0, availableQuantity);
        _stockLabel.Text = available > 0
            ? $"Доступно: {available} шт."
            : "Нет в наличии";
        _quantityBox.Maximum = Math.Max(1, available);
        _quantityBox.Value = 1;
        _quantityBox.Enabled = available > 0;
        _addButton.Enabled = available > 0;
    }

    public void SetSelected(bool selected)
    {
        Tag = selected ? "product-card-selected" : "product-card";
        _selectionBar.Tag = selected ? "accent" : "product-card-selection";
        Ui.ApplyTheme(this);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            var image = _imageBox.Image;
            _imageBox.Image = null;
            image?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            BackColor = Color.Transparent,
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Padding = new Padding(10, 6, 10, 10),
            RowCount = 8
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 4));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 124));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        _selectionBar.Dock = DockStyle.Fill;
        _selectionBar.Margin = new Padding(0);
        _selectionBar.Tag = "product-card-selection";
        root.Controls.Add(_selectionBar, 0, 0);

        _imageBox.BorderStyle = BorderStyle.FixedSingle;
        _imageBox.Dock = DockStyle.Fill;
        _imageBox.Margin = new Padding(0, 6, 0, 6);
        _imageBox.SizeMode = PictureBoxSizeMode.Zoom;
        _imageBox.Image = ProductImages.Load(Product);
        root.Controls.Add(_imageBox, 0, 1);

        root.Controls.Add(Label(Product.Name, 10.5F, FontStyle.Bold), 0, 2);
        root.Controls.Add(Label(Product.CategoryName, 8.7F, FontStyle.Regular, "muted"), 0, 3);
        root.Controls.Add(Label($"{Product.Price:N2} руб.", 10.5F, FontStyle.Bold, "gold"), 0, 4);

        _stockLabel.Dock = DockStyle.Fill;
        _stockLabel.Font = new Font("Segoe UI", 8.8F, FontStyle.Regular, GraphicsUnit.Point);
        _stockLabel.Tag = "muted";
        _stockLabel.TextAlign = ContentAlignment.MiddleLeft;
        root.Controls.Add(_stockLabel, 0, 5);

        root.Controls.Add(BuildQuantityPanel(), 0, 6);

        _addButton.Click += (_, _) =>
        {
            Selected?.Invoke(this, EventArgs.Empty);
            AddRequested?.Invoke(this, new ProductQuantityEventArgs(Product, Convert.ToInt32(_quantityBox.Value)));
        };
        root.Controls.Add(_addButton, 0, 7);

        Controls.Add(root);
    }

    private Control BuildQuantityPanel()
    {
        var panel = new TableLayoutPanel
        {
            BackColor = Color.Transparent,
            ColumnCount = 2,
            Dock = DockStyle.Fill
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68));

        panel.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 8.8F, FontStyle.Bold, GraphicsUnit.Point),
            Text = "Количество:",
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        _quantityBox.Dock = DockStyle.Fill;
        _quantityBox.Minimum = 1;
        _quantityBox.Maximum = 1;
        panel.Controls.Add(_quantityBox, 1, 0);
        return panel;
    }

    private void WireSelection(Control control)
    {
        if (ReferenceEquals(control, _addButton) || ReferenceEquals(control, _quantityBox))
        {
            return;
        }

        control.Click += (_, _) => Selected?.Invoke(this, EventArgs.Empty);
        foreach (Control child in control.Controls)
        {
            WireSelection(child);
        }
    }

    private static Label Label(string text, float size, FontStyle style, string? tag = null) => new()
    {
        BackColor = Color.Transparent,
        Dock = DockStyle.Fill,
        Font = new Font("Segoe UI", size, style, GraphicsUnit.Point),
        Tag = tag,
        Text = text,
        TextAlign = ContentAlignment.MiddleLeft
    };
}

internal sealed class ProductQuantityEventArgs(Product product, int quantity) : EventArgs
{
    public Product Product { get; } = product;
    public int Quantity { get; } = quantity;
}
