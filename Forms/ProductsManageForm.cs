using DiagnostikaMStore.Data;
using DiagnostikaMStore.Models;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Forms;

internal sealed class ProductsManageForm : Form
{
    private readonly ProductRepository _productRepository = new();
    private readonly BindingSource _productsSource = new();
    private readonly DataGridView _productsGrid = Ui.Grid();

    public ProductsManageForm()
    {
        Ui.ConfigureForm(this, "Управление товарами", 1040, 620);
        BuildLayout();
        LoadProducts();
        AutoRefresh.EveryFiveSeconds(this, LoadProducts);
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            RowCount = 3,
            ColumnCount = 1
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        root.Controls.Add(Ui.Header("Товары"), 0, 0);
        root.Controls.Add(BuildButtons(), 0, 1);

        ConfigureGrid();
        root.Controls.Add(_productsGrid, 0, 2);
        Controls.Add(root);
    }

    private Control BuildButtons()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 5
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));

        var addButton = Ui.Button("Добавить");
        addButton.Click += (_, _) => AddProduct();
        panel.Controls.Add(addButton, 0, 0);

        var editButton = Ui.Button("Редактировать");
        editButton.Click += (_, _) => EditProduct();
        panel.Controls.Add(editButton, 1, 0);

        var deleteButton = Ui.Button("Удалить", ButtonKind.Danger);
        deleteButton.Click += (_, _) => DeleteProduct();
        panel.Controls.Add(deleteButton, 2, 0);

        var backButton = Ui.BackButton();
        backButton.Click += (_, _) => Close();
        panel.Controls.Add(backButton, 4, 0);
        CancelButton = backButton;

        return panel;
    }

    private void ConfigureGrid()
    {
        _productsGrid.DataSource = _productsSource;
        _productsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "Id", Width = 55 });
        _productsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Категория", DataPropertyName = "CategoryName", Width = 160 });
        _productsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Наименование", DataPropertyName = "Name", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _productsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Цена", DataPropertyName = "Price", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
        _productsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "В наличии", DataPropertyName = "Quantity", Width = 100 });
        _productsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Изображение", DataPropertyName = "Image", Width = 150 });
    }

    private Product? SelectedProduct => _productsSource.Current as Product;

    private void LoadProducts()
    {
        try
        {
            _productsSource.DataSource = _productRepository.GetProducts();
        }
        catch (Exception exception)
        {
            Ui.ShowError(exception);
        }
    }

    private void AddProduct()
    {
        using var form = new ProductEditForm();
        if (form.ShowDialog(this) != DialogResult.OK || form.EditedProduct is null)
        {
            return;
        }

        try
        {
            _productRepository.Add(form.EditedProduct);
            LoadProducts();
        }
        catch (Exception exception)
        {
            Ui.ShowError(exception);
        }
    }

    private void EditProduct()
    {
        var selected = SelectedProduct;
        if (selected is null)
        {
            Ui.ShowInfo("Выберите товар.");
            return;
        }

        using var form = new ProductEditForm(selected);
        if (form.ShowDialog(this) != DialogResult.OK || form.EditedProduct is null)
        {
            return;
        }

        try
        {
            _productRepository.Update(form.EditedProduct);
            LoadProducts();
        }
        catch (Exception exception)
        {
            Ui.ShowError(exception);
        }
    }

    private void DeleteProduct()
    {
        var selected = SelectedProduct;
        if (selected is null)
        {
            Ui.ShowInfo("Выберите товар.");
            return;
        }

        var result = MessageBox.Show(
            $"Удалить товар \"{selected.Name}\"?",
            "Подтверждение",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _productRepository.Delete(selected.Id);
            LoadProducts();
        }
        catch (Exception exception)
        {
            Ui.ShowError(exception);
        }
    }
}
