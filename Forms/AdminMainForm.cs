using DiagnostikaMStore.Models;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Forms;

internal sealed class AdminMainForm : Form
{
    private readonly CurrentUser _user;

    public AdminMainForm(CurrentUser user)
    {
        _user = user;
        Ui.ConfigureForm(this, "Административный интерфейс", 560, 420);
        BuildLayout();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
            RowCount = 7,
            ColumnCount = 2
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 64));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        root.Controls.Add(Ui.Header($"Администратор: {_user.FullName}"), 0, 0);

        var profileButton = Ui.IconButton("\U0001F464");
        profileButton.Click += (_, _) => OpenProfile();
        root.Controls.Add(profileButton, 1, 0);

        var productsButton = Ui.Button("Управление товарами");
        productsButton.Click += (_, _) => new ProductsManageForm().ShowDialog(this);
        root.SetColumnSpan(productsButton, 2);
        root.Controls.Add(productsButton, 0, 1);

        var ordersButton = Ui.Button("Управление заказами");
        ordersButton.Click += (_, _) => new OrdersManageForm().ShowDialog(this);
        root.SetColumnSpan(ordersButton, 2);
        root.Controls.Add(ordersButton, 0, 2);

        var workflowButton = Ui.Button("Подтверждение новых заказов");
        workflowButton.Click += (_, _) => new EmployeeOrdersForm(_user).ShowDialog(this);
        root.SetColumnSpan(workflowButton, 2);
        root.Controls.Add(workflowButton, 0, 3);

        var usersButton = Ui.Button("Пользователи");
        usersButton.Click += (_, _) => new UsersForm().ShowDialog(this);
        root.SetColumnSpan(usersButton, 2);
        root.Controls.Add(usersButton, 0, 4);

        Controls.Add(root);
    }

    private void OpenProfile()
    {
        using var profileForm = new ProfileForm(_user);
        if (profileForm.ShowDialog(this) == DialogResult.Abort)
        {
            Close();
        }
    }
}
