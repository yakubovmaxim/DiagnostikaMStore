using DiagnostikaMStore.Controls;
using DiagnostikaMStore.Data;
using DiagnostikaMStore.Models;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Forms;

internal sealed class CartForm : Form
{
    private readonly CurrentUser _user;
    private readonly List<CartItem> _cart;
    private readonly OrderRepository _orderRepository = new();
    private readonly BindingSource _cartSource = new();
    private readonly DataGridView _cartGrid = Ui.Grid();
    private readonly NumericUpDown _quantityBox = new();
    private readonly TextBox _addressBox = Ui.TextBox(multiline: true);
    private readonly ToggleSwitch _insuranceSwitch = new();
    private readonly Label _itemsTotalLabel = TotalLabel();
    private readonly Label _deliveryTotalLabel = TotalLabel();
    private readonly Label _insuranceTotalLabel = TotalLabel();
    private readonly Label _totalLabel = TotalLabel(emphasized: true);

    public CartForm(CurrentUser user, List<CartItem> cart)
    {
        _user = user;
        _cart = cart;
        Ui.ConfigureForm(this, "Корзина", 980, 720);
        BuildLayout();
        RefreshCart();
    }

    private decimal ItemsTotal => _cart.Sum(item => item.LineTotal);
    private decimal InsurancePrice => _insuranceSwitch.Checked
        ? Math.Round(ItemsTotal * OrderCheckout.InsuranceRate, 2)
        : 0m;
    private decimal TotalPrice => ItemsTotal + OrderCheckout.StandardDeliveryPrice + InsurancePrice;

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            RowCount = 5,
            ColumnCount = 1
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 210));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

        root.Controls.Add(BuildHeaderPanel(), 0, 0);

        ConfigureGrid();
        root.Controls.Add(_cartGrid, 0, 1);
        root.Controls.Add(BuildEditPanel(), 0, 2);
        root.Controls.Add(BuildCheckoutPanel(), 0, 3);
        root.Controls.Add(BuildBottomPanel(), 0, 4);
        Controls.Add(root);
    }

    private static Control BuildHeaderPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 54));

        panel.Controls.Add(Ui.Header("Корзина"), 0, 0);
        panel.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point),
            Tag = "gold",
            Text = "Доставка по всей России",
            TextAlign = ContentAlignment.MiddleRight
        }, 1, 0);
        panel.Controls.Add(Ui.ThemeToggleButton(), 2, 0);
        return panel;
    }

    private void ConfigureGrid()
    {
        _cartGrid.DataSource = _cartSource;
        _cartGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Товар", DataPropertyName = "ProductName", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _cartGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Цена", DataPropertyName = "Price", Width = 140, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
        _cartGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Кол-во", DataPropertyName = "Quantity", Width = 90 });
        _cartGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Сумма", DataPropertyName = "LineTotal", Width = 150, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
        _cartGrid.SelectionChanged += (_, _) => SyncQuantityBox();
    }

    private Control BuildEditPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        _quantityBox.Dock = DockStyle.Fill;
        _quantityBox.Minimum = 1;
        _quantityBox.Maximum = 999;
        panel.Controls.Add(_quantityBox, 0, 0);

        var updateButton = Ui.Button("Изменить");
        updateButton.Click += (_, _) => UpdateQuantity();
        panel.Controls.Add(updateButton, 1, 0);

        var removeButton = Ui.Button("Удалить", ButtonKind.Danger);
        removeButton.Click += (_, _) => RemoveSelected();
        panel.Controls.Add(removeButton, 2, 0);

        panel.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Tag = "muted",
            Text = "Выберите товар, чтобы изменить количество",
            TextAlign = ContentAlignment.MiddleRight
        }, 3, 0);

        return panel;
    }

    private Control BuildCheckoutPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(0, 10, 0, 6),
            ColumnCount = 2,
            RowCount = 1
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));

        panel.Controls.Add(BuildDeliveryPanel(), 0, 0);
        panel.Controls.Add(BuildSummaryPanel(), 1, 0);
        return panel;
    }

    private Control BuildDeliveryPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 14, 0),
            RowCount = 4,
            ColumnCount = 1
        };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));

        panel.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point),
            Text = "Адрес доставки",
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        _addressBox.PlaceholderText = "Город, улица, дом, получатель";
        panel.Controls.Add(_addressBox, 0, 1);

        panel.Controls.Add(InfoRow("Способ оплаты:", "Наличными при получении"), 0, 2);
        panel.Controls.Add(InfoRow("Условия:", "Стоимость доставки уточняется по телефону"), 0, 3);
        return panel;
    }

    private Control BuildSummaryPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 5,
            ColumnCount = 1
        };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 31));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 31));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 31));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

        panel.Controls.Add(BuildInsurancePanel(), 0, 0);
        panel.Controls.Add(_itemsTotalLabel, 0, 1);
        panel.Controls.Add(_deliveryTotalLabel, 0, 2);
        panel.Controls.Add(_insuranceTotalLabel, 0, 3);
        panel.Controls.Add(_totalLabel, 0, 4);
        return panel;
    }

    private Control BuildInsurancePanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62));

        panel.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
            Text = "Страховка заказа (1%)",
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        _insuranceSwitch.Anchor = AnchorStyles.Right;
        _insuranceSwitch.CheckedChanged += (_, _) => UpdateTotals();
        panel.Controls.Add(_insuranceSwitch, 1, 0);
        return panel;
    }

    private Control BuildBottomPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));

        var orderButton = Ui.Button("Оформить заказ");
        orderButton.Click += (_, _) => CreateOrder();
        panel.Controls.Add(orderButton, 1, 0);

        var closeButton = Ui.BackButton();
        closeButton.Click += (_, _) => Close();
        panel.Controls.Add(closeButton, 2, 0);

        CancelButton = closeButton;
        return panel;
    }

    private CartItem? SelectedItem => _cartSource.Current as CartItem;

    private void SyncQuantityBox()
    {
        var item = SelectedItem;
        if (item is null)
        {
            return;
        }

        _quantityBox.Maximum = Math.Max(1, item.AvailableQuantity);
        _quantityBox.Value = Math.Min(item.Quantity, Convert.ToInt32(_quantityBox.Maximum));
    }

    private void RefreshCart()
    {
        _cartSource.DataSource = null;
        _cartSource.DataSource = _cart;
        SyncQuantityBox();
        UpdateTotals();
    }

    private void UpdateTotals()
    {
        _itemsTotalLabel.Text = $"Товары: {ItemsTotal:N2} руб.";
        _deliveryTotalLabel.Text = "Доставка: уточняется по телефону";
        _insuranceTotalLabel.Text = $"Страховка: {InsurancePrice:N2} руб.";
        _totalLabel.Text = $"Итого без доставки: {TotalPrice:N2} руб.";
    }

    private void UpdateQuantity()
    {
        var item = SelectedItem;
        if (item is null)
        {
            return;
        }

        item.Quantity = Convert.ToInt32(_quantityBox.Value);
        RefreshCart();
    }

    private void RemoveSelected()
    {
        var item = SelectedItem;
        if (item is null)
        {
            return;
        }

        _cart.Remove(item);
        RefreshCart();
    }

    private void CreateOrder()
    {
        if (_cart.Count == 0)
        {
            Ui.ShowInfo("Корзина пуста.");
            return;
        }

        if (string.IsNullOrWhiteSpace(_addressBox.Text))
        {
            Ui.ShowInfo("Введите адрес доставки.");
            _addressBox.Focus();
            return;
        }

        var checkout = new OrderCheckout
        {
            DeliveryAddress = _addressBox.Text.Trim(),
            ItemsPrice = ItemsTotal,
            DeliveryPrice = OrderCheckout.StandardDeliveryPrice,
            InsuranceEnabled = _insuranceSwitch.Checked,
            InsurancePrice = InsurancePrice
        };

        try
        {
            var orderId = _orderRepository.CreateOrder(_user.Id, _cart, checkout);
            _cart.Clear();
            RefreshCart();
            Ui.ShowInfo($"Заказ №{orderId} оформлен. Итог без доставки: {checkout.TotalPrice:N2} руб. Стоимость доставки уточняется по телефону.");
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception exception)
        {
            Ui.ShowError(exception);
        }
    }

    private static Label TotalLabel(bool emphasized = false) => new()
    {
        Dock = DockStyle.Fill,
        Font = new Font("Segoe UI", emphasized ? 11F : 9.5F, FontStyle.Bold, GraphicsUnit.Point),
        Tag = emphasized ? "gold" : null,
        TextAlign = ContentAlignment.MiddleRight
    };

    private static Control InfoRow(string caption, string value)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point),
            Tag = "muted",
            Text = caption,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);
        panel.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point),
            Text = value,
            TextAlign = ContentAlignment.MiddleLeft
        }, 1, 0);
        return panel;
    }
}
