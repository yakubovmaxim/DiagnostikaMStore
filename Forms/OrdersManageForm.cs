using DiagnostikaMStore.Controls;
using DiagnostikaMStore.Data;
using DiagnostikaMStore.Models;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Forms;

internal sealed class OrdersManageForm : Form
{
    private readonly OrderRepository _orderRepository = new();
    private readonly BindingSource _ordersSource = new();
    private readonly BindingSource _itemsSource = new();
    private readonly DataGridView _ordersGrid = Ui.Grid();
    private readonly DataGridView _itemsGrid = Ui.Grid();
    private readonly ComboBox _statusBox = new();
    private readonly OrderStatusPanel _statusPanel = new();

    public OrdersManageForm()
    {
        Ui.ConfigureForm(this, "Управление заказами", 1240, 680);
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
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

        root.Controls.Add(Ui.Header("Заказы"), 0, 0);
        root.Controls.Add(BuildStatusPanel(), 0, 1);

        ConfigureOrdersGrid();
        ConfigureItemsGrid();
        root.Controls.Add(_statusPanel, 0, 2);
        root.Controls.Add(_ordersGrid, 0, 3);
        root.Controls.Add(_itemsGrid, 0, 4);
        Controls.Add(root);
    }

    private Control BuildStatusPanel()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 5
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));

        _statusBox.Dock = DockStyle.Fill;
        _statusBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _statusBox.DataSource = OrderRepository.Statuses.ToList();
        panel.Controls.Add(_statusBox, 0, 0);

        var saveStatusButton = Ui.Button("Сохранить статус");
        saveStatusButton.Click += (_, _) => SaveSelectedStatus();
        panel.Controls.Add(saveStatusButton, 1, 0);

        var cancelButton = Ui.Button("Отменить заказ", ButtonKind.Danger);
        cancelButton.Click += (_, _) => CancelSelected();
        panel.Controls.Add(cancelButton, 2, 0);

        var backButton = Ui.BackButton();
        backButton.Click += (_, _) => Close();
        panel.Controls.Add(backButton, 4, 0);
        CancelButton = backButton;

        return panel;
    }

    private void ConfigureOrdersGrid()
    {
        _ordersGrid.DataSource = _ordersSource;
        _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "№", DataPropertyName = "Id", Width = 70 });
        _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Пользователь", DataPropertyName = "UserName", Width = 170 });
        _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Статус", DataPropertyName = "Status", Width = 140 });
        _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Адрес доставки", DataPropertyName = "DeliveryAddress", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Оплата", DataPropertyName = "PaymentMethod", Width = 190 });
        _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Сумма", DataPropertyName = "TotalPrice", Width = 130, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
        _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Дата", DataPropertyName = "CreatedAt", Width = 150, DefaultCellStyle = new DataGridViewCellStyle { Format = "g" } });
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

    private Order? SelectedOrder => _ordersSource.Current as Order;

    private void LoadOrders()
    {
        try
        {
            _ordersSource.DataSource = _orderRepository.GetAllOrders();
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
            var order = SelectedOrder;
            _statusPanel.SetOrder(order);
            _itemsSource.DataSource = order is null ? new List<OrderItem>() : _orderRepository.GetOrderItems(order.Id);
            if (order is not null)
            {
                _statusBox.SelectedItem = order.Status;
            }
        }
        catch (Exception exception)
        {
            Ui.ShowError(exception);
        }
    }

    private void SaveSelectedStatus()
    {
        var order = SelectedOrder;
        if (order is null)
        {
            Ui.ShowInfo("Выберите заказ.");
            return;
        }

        if (_statusBox.SelectedItem is not string status)
        {
            return;
        }

        try
        {
            _orderRepository.UpdateStatus(order.Id, status);
            LoadOrders();
            Ui.ShowInfo($"Статус заказа №{order.Id} изменен: {status}.");
        }
        catch (Exception exception)
        {
            Ui.ShowError(exception);
        }
    }

    private void CancelSelected()
    {
        var order = SelectedOrder;
        if (order is null)
        {
            Ui.ShowInfo("Выберите заказ.");
            return;
        }

        if (string.Equals(order.Status, "Доставлен", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(order.Status, "Отменен", StringComparison.OrdinalIgnoreCase))
        {
            Ui.ShowInfo("Этот заказ уже нельзя отменить.");
            return;
        }

        try
        {
            _orderRepository.UpdateStatus(order.Id, "Отменен");
            LoadOrders();
            Ui.ShowInfo($"Заказ №{order.Id} отменен.");
        }
        catch (Exception exception)
        {
            Ui.ShowError(exception);
        }
    }
}
