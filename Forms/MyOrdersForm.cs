using DiagnostikaMStore.Controls;
using DiagnostikaMStore.Data;
using DiagnostikaMStore.Models;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Forms;

internal sealed class MyOrdersForm : Form
{
    private readonly CurrentUser _user;
    private readonly OrderRepository _orderRepository = new();
    private readonly BindingSource _ordersSource = new();
    private readonly BindingSource _itemsSource = new();
    private readonly DataGridView _ordersGrid = Ui.Grid();
    private readonly DataGridView _itemsGrid = Ui.Grid();
    private readonly OrderStatusPanel _statusPanel = new();

    public MyOrdersForm(CurrentUser user)
    {
        _user = user;
        Ui.ConfigureForm(this, "Мои заказы", 1120, 600);
        BuildLayout();
        LoadOrders();
        AutoRefresh.EveryFiveSeconds(this, LoadOrders);
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            RowCount = 5,
            ColumnCount = 1
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        root.Controls.Add(Ui.Header("Мои заказы"), 0, 0);

        ConfigureOrdersGrid();
        ConfigureItemsGrid();
        root.Controls.Add(_statusPanel, 0, 1);
        root.Controls.Add(_ordersGrid, 0, 2);
        root.Controls.Add(_itemsGrid, 0, 3);
        root.Controls.Add(BuildBottomPanel(), 0, 4);
        Controls.Add(root);
    }

    private Control BuildBottomPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));

        var backButton = Ui.BackButton();
        backButton.Click += (_, _) => Close();
        panel.Controls.Add(backButton, 1, 0);
        CancelButton = backButton;

        return panel;
    }

    private void ConfigureOrdersGrid()
    {
        _ordersGrid.DataSource = _ordersSource;
        _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "№", DataPropertyName = "Id", Width = 70 });
        _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Статус", DataPropertyName = "Status", Width = 140 });
        _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Адрес доставки", DataPropertyName = "DeliveryAddress", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Оплата", DataPropertyName = "PaymentMethod", Width = 190 });
        _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Сумма", DataPropertyName = "TotalPrice", Width = 130, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
        _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Дата", DataPropertyName = "CreatedAt", Width = 145, DefaultCellStyle = new DataGridViewCellStyle { Format = "g" } });
        _ordersGrid.CellFormatting += (_, eventArgs) =>
        {
            if (_ordersGrid.Columns[eventArgs.ColumnIndex].DataPropertyName == nameof(Order.Status))
            {
                OrderStatusUi.FormatStatusCell(eventArgs);
            }
        };
        _ordersGrid.SelectionChanged += (_, _) => LoadSelectedItems();
    }

    private void ConfigureItemsGrid()
    {
        _itemsGrid.DataSource = _itemsSource;
        _itemsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Товар", DataPropertyName = "ProductName", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _itemsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Кол-во", DataPropertyName = "Quantity", Width = 90 });
        _itemsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Цена", DataPropertyName = "Price", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
        _itemsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Сумма", DataPropertyName = "LineTotal", Width = 130, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
    }

    private void LoadOrders()
    {
        try
        {
            _ordersSource.DataSource = _orderRepository.GetOrdersByUser(_user.Id);
            LoadSelectedItems();
        }
        catch (Exception exception)
        {
            Ui.ShowError(exception);
        }
    }

    private void LoadSelectedItems()
    {
        try
        {
            var order = _ordersSource.Current as Order;
            _statusPanel.SetOrder(order);
            _itemsSource.DataSource = order is null ? new List<OrderItem>() : _orderRepository.GetOrderItems(order.Id);
        }
        catch (Exception exception)
        {
            Ui.ShowError(exception);
        }
    }
}
