using DiagnostikaMStore.Data;
using DiagnostikaMStore.Models;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Forms;

internal sealed class ProductEditForm : Form
{
    private readonly ProductRepository _productRepository = new();
    private readonly Product? _sourceProduct;
    private readonly ComboBox _categoryBox = new();
    private readonly TextBox _nameBox = Ui.TextBox();
    private readonly TextBox _descriptionBox = Ui.TextBox(multiline: true);
    private readonly TextBox _characteristicsBox = Ui.TextBox(multiline: true);
    private readonly NumericUpDown _priceBox = new();
    private readonly NumericUpDown _quantityBox = new();
    private readonly TextBox _imageBox = Ui.TextBox();
    private readonly Label _errorLabel = new();

    public ProductEditForm(Product? product = null)
    {
        _sourceProduct = product;
        Ui.ConfigureForm(this, product is null ? "Добавление товара" : "Редактирование товара", 680, 680);
        BuildLayout();
        LoadCategories();
        FillProduct();
    }

    public Product? EditedProduct { get; private set; }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
            RowCount = 10,
            ColumnCount = 1
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));

        root.Controls.Add(Ui.Header(_sourceProduct is null ? "Добавление товара" : "Редактирование товара"), 0, 0);

        _categoryBox.Dock = DockStyle.Fill;
        _categoryBox.DropDownStyle = ComboBoxStyle.DropDownList;
        root.Controls.Add(Field("Категория", _categoryBox), 0, 1);
        root.Controls.Add(Field("Наименование", _nameBox), 0, 2);
        root.Controls.Add(Field("Описание", _descriptionBox), 0, 3);
        root.Controls.Add(Field("Характеристики", _characteristicsBox), 0, 4);

        _priceBox.Dock = DockStyle.Fill;
        _priceBox.Minimum = 0;
        _priceBox.Maximum = 100000000;
        _priceBox.DecimalPlaces = 2;
        _priceBox.Increment = 1000;
        root.Controls.Add(Field("Цена", _priceBox), 0, 5);

        _quantityBox.Dock = DockStyle.Fill;
        _quantityBox.Minimum = 0;
        _quantityBox.Maximum = 1000000;
        root.Controls.Add(Field("В наличии", _quantityBox), 0, 6);
        root.Controls.Add(Field("Изображение", _imageBox), 0, 7);

        _errorLabel.Dock = DockStyle.Fill;
        _errorLabel.ForeColor = Color.Firebrick;
        root.Controls.Add(_errorLabel, 0, 8);

        var saveButton = Ui.Button("Сохранить");
        saveButton.Click += SaveButton_Click;

        var backButton = Ui.BackButton("Отмена");
        backButton.Click += (_, _) => Close();

        var actions = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2
        };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        actions.Controls.Add(saveButton, 0, 0);
        actions.Controls.Add(backButton, 1, 0);
        root.Controls.Add(actions, 0, 9);
        Controls.Add(root);
        AcceptButton = saveButton;
        CancelButton = backButton;
    }

    private static Control Field(string label, Control editor)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.Controls.Add(new Label
        {
            Text = label,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft
        }, 0, 0);
        panel.Controls.Add(editor, 0, 1);
        return panel;
    }

    private void LoadCategories()
    {
        try
        {
            var categories = _productRepository.GetCategories();
            _categoryBox.DataSource = categories;
            _categoryBox.DisplayMember = nameof(Category.Name);
            _categoryBox.ValueMember = nameof(Category.Id);
        }
        catch (Exception exception)
        {
            Ui.ShowError(exception);
        }
    }

    private void FillProduct()
    {
        if (_sourceProduct is null)
        {
            return;
        }

        _categoryBox.SelectedValue = _sourceProduct.CategoryId;
        _nameBox.Text = _sourceProduct.Name;
        _descriptionBox.Text = _sourceProduct.Description;
        _characteristicsBox.Text = _sourceProduct.Characteristics;
        _priceBox.Value = Math.Min(_priceBox.Maximum, Math.Max(_priceBox.Minimum, _sourceProduct.Price));
        _quantityBox.Value = Math.Min(_quantityBox.Maximum, Math.Max(_quantityBox.Minimum, _sourceProduct.Quantity));
        _imageBox.Text = _sourceProduct.Image;
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        _errorLabel.Text = string.Empty;

        if (_categoryBox.SelectedItem is not Category category)
        {
            _errorLabel.Text = "Выберите категорию.";
            return;
        }

        if (string.IsNullOrWhiteSpace(_nameBox.Text))
        {
            _errorLabel.Text = "Введите наименование товара.";
            return;
        }

        EditedProduct = new Product
        {
            Id = _sourceProduct?.Id ?? 0,
            CategoryId = category.Id,
            CategoryName = category.Name,
            Name = _nameBox.Text.Trim(),
            Description = _descriptionBox.Text.Trim(),
            Characteristics = _characteristicsBox.Text.Trim(),
            Price = _priceBox.Value,
            Quantity = Convert.ToInt32(_quantityBox.Value),
            Image = _imageBox.Text.Trim()
        };

        DialogResult = DialogResult.OK;
        Close();
    }
}
