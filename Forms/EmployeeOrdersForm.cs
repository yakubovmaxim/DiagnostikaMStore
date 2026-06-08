using DiagnostikaMStore.Controls;
using DiagnostikaMStore.Data;
using DiagnostikaMStore.Models;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Forms;

internal sealed class EmployeeOrdersForm : Form
{
    private readonly CurrentUser _user;
    private readonly OrderRepository _orderRepository = new();
    private readonly BindingSource _ordersSource = new();
    private readonly BindingSource _itemsSource = new();
    private readonly DataGridView _ordersGrid = Ui.Grid();
    private readonly DataGridView _itemsGrid = Ui.Grid();
    private readonly OrderStatusPanel _statusPanel = new();
    private readonly Button _actionButton = Ui.Button("Изменить этап");

    public EmployeeOrdersForm(CurrentUser user)
    {
        _user = user;
        Ui.ConfigureForm(this, $"{user.RoleName}: заказы", 1220, 700);
        BuildLayout();
        LoadOrders();
        AutoRefresh.EveryFiveSeconds(this, LoadOrders);
    }

    private Order? SelectedOrder => _ordersSource.Current as Order;

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            RowCount = 6,
            ColumnCount = 1
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

        root.Controls.Add(Ui.Header($"{_user.RoleName}: рабочие заказы"), 0, 0);
        root.Controls.Add(BuildInfoPanel(), 0, 1);
        root.Controls.Add(_statusPanel, 0, 2);

        ConfigureOrdersGrid();
        ConfigureItemsGrid();
        root.Controls.Add(_ordersGrid, 0, 3);
        root.Controls.Add(_itemsGrid, 0, 4);
        root.Controls.Add(BuildBottomPanel(), 0, 5);
        Controls.Add(root);
    }

    private Control BuildInfoPanel()
    {
        return new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point),
            Tag = "muted",
            Text = Instruction(),
            TextAlign = ContentAlignment.MiddleLeft
        };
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
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));

        _actionButton.Click += (_, _) => AdvanceOrder();
        panel.Controls.Add(_actionButton, 1, 0);

        var backButton = Ui.BackButton();
        backButton.Click += (_, _) => Close();
        panel.Controls.Add(backButton, 2, 0);
        CancelButton = backButton;
        return panel;
    }

    private void ConfigureOrdersGrid()
    {
        _ordersGrid.DataSource = _ordersSource;
        _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "№", DataPropertyName = "Id", Width = 60 });
        _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Клиент", DataPropertyName = "UserName", Width = 180 });
        _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Статус", DataPropertyName = "Status", Width = 175 });
        _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Адрес доставки", DataPropertyName = "DeliveryAddress", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Оплата", DataPropertyName = "PaymentMethod", Width = 190 });
        _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Сумма", DataPropertyName = "TotalPrice", Width = 130, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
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
        _itemsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Цена", DataPropertyName = "Price", Width = 130, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
        _itemsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Сумма", DataPropertyName = "LineTotal", Width = 140, DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" } });
    }

    private void LoadOrders()
    {
        try
        {
            _ordersSource.DataSource = _orderRepository.GetOrdersForRole(_user.RoleId);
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
            UpdateActionButton(order);
        }
        catch (Exception exception)
        {
            Ui.ShowError(exception);
        }
    }

    private void UpdateActionButton(Order? order)
    {
        var nextStatus = order is null ? null : _orderRepository.GetNextStatus(_user.RoleId, order.Status);
        _actionButton.Enabled = nextStatus is not null;
        _actionButton.Text = nextStatus is null ? "Выберите заказ" : ActionText(nextStatus);
    }

    private void AdvanceOrder()
    {
        var order = SelectedOrder;
        var nextStatus = order is null ? null : _orderRepository.GetNextStatus(_user.RoleId, order.Status);
        if (order is null || nextStatus is null)
        {
            return;
        }

        try
        {
            _orderRepository.UpdateStatus(order.Id, nextStatus);
            Ui.ShowInfo($"Заказ №{order.Id}: {nextStatus}.");
            LoadOrders();
        }
        catch (Exception exception)
        {
            Ui.ShowError(exception);
        }
    }

    private string Instruction()
    {
        return _user.RoleId switch
        {
            RoleIds.Administrator => "Подтвердите новый заказ, чтобы передать его менеджеру заказов.",
            RoleIds.OrderManager => "Примите подтвержденный заказ и передайте его сотруднику склада.",
            RoleIds.Picker => "Примите заказ на складе и отметьте завершение сборки.",
            RoleIds.Courier => "Примите собранный заказ и отметьте доставку получателю.",
            _ => string.Empty
        };
    }

    private static string ActionText(string nextStatus)
    {
        return nextStatus switch
        {
            "Подтвержден" => "Подтвердить заказ",
            "Принят менеджером" => "Принять заказ",
            "Передан на сборку" => "Передать на сборку",
            "Сборка заказа" => "Принять на сборку",
            "Собран" => "Завершить сборку",
            "В доставке" => "Принять доставку",
            "Доставлен" => "Заказ доставлен",
            _ => "Изменить этап"
        };
    }
}
