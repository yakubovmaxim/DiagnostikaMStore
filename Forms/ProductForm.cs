using DiagnostikaMStore.Models;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Forms;

internal sealed class ProductForm : Form
{
    private readonly Product _product;
    private readonly int _maxQuantity;
    private readonly NumericUpDown _quantityBox = new();

    public ProductForm(Product product, int? maxQuantity = null)
    {
        _product = product;
        _maxQuantity = Math.Max(0, maxQuantity ?? product.Quantity);
        RequestedQuantity = 1;
        Ui.ConfigureForm(this, "Карточка товара", 620, 640);
        BuildLayout();
    }

    public int RequestedQuantity { get; private set; }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
            RowCount = 9,
            ColumnCount = 1
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 160));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        root.Controls.Add(Ui.Header(_product.Name), 0, 0);
        root.Controls.Add(Value("Категория", _product.CategoryName), 0, 1);
        root.Controls.Add(Value("Цена и наличие", $"{_product.Price:N2} руб. | в наличии {_product.Quantity} шт."), 0, 2);
        root.Controls.Add(ProductImage(), 0, 3);
        root.Controls.Add(Multiline("Описание", _product.Description), 0, 4);
        root.Controls.Add(Multiline("Характеристики", _product.Characteristics), 0, 5);
        root.Controls.Add(Value("Изображение", string.IsNullOrWhiteSpace(_product.Image) ? "не указано" : _product.Image), 0, 6);

        _quantityBox.Dock = DockStyle.Fill;
        _quantityBox.Minimum = 1;
        _quantityBox.Maximum = Math.Max(1, _maxQuantity);
        _quantityBox.Enabled = _maxQuantity > 0;
        root.Controls.Add(Value("Количество к заказу", _quantityBox), 0, 7);

        var addButton = Ui.Button("Добавить в корзину");
        addButton.Enabled = _maxQuantity > 0;
        addButton.Click += (_, _) =>
        {
            RequestedQuantity = Convert.ToInt32(_quantityBox.Value);
            DialogResult = DialogResult.OK;
            Close();
        };

        var backButton = Ui.BackButton();
        backButton.Click += (_, _) => Close();

        var actions = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2
        };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        actions.Controls.Add(addButton, 0, 0);
        actions.Controls.Add(backButton, 1, 0);
        root.Controls.Add(actions, 0, 8);

        Controls.Add(root);
        AcceptButton = addButton;
        CancelButton = backButton;
    }

    private static Control Value(string label, string value)
    {
        return Value(label, new Label
        {
            Text = value,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        });
    }

    private static Control Value(string label, Control editor)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.Controls.Add(new Label
        {
            Text = label,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        panel.Controls.Add(editor, 1, 0);
        return panel;
    }

    private static Control Multiline(string label, string value)
    {
        var box = Ui.TextBox(multiline: true);
        box.Text = value;
        box.ReadOnly = true;
        return Value(label, box);
    }

    private Control ProductImage()
    {
        var picture = new PictureBox
        {
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Dock = DockStyle.Fill,
            Image = ProductImages.Load(_product),
            SizeMode = PictureBoxSizeMode.Zoom
        };

        return Value("Фото", picture);
    }
}
