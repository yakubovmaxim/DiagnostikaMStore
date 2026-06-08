using DiagnostikaMStore.Data;
using DiagnostikaMStore.Models;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Forms;

internal sealed class UsersForm : Form
{
    private readonly UserRepository _userRepository = new();
    private readonly BindingSource _usersSource = new();
    private readonly DataGridView _usersGrid = Ui.Grid();

    public UsersForm()
    {
        Ui.ConfigureForm(this, "Пользователи", 900, 560);
        BuildLayout();
        LoadUsers();
        AutoRefresh.EveryFiveSeconds(this, LoadUsers);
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

        root.Controls.Add(Ui.Header("Пользователи системы"), 0, 0);

        root.Controls.Add(BuildButtons(), 0, 1);

        ConfigureGrid();
        root.Controls.Add(_usersGrid, 0, 2);
        Controls.Add(root);
    }

    private Control BuildButtons()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));

        var editButton = Ui.Button("Редактировать");
        editButton.Click += (_, _) => EditSelected();
        panel.Controls.Add(editButton, 0, 0);

        var backButton = Ui.BackButton();
        backButton.Click += (_, _) => Close();
        panel.Controls.Add(backButton, 2, 0);
        CancelButton = backButton;

        return panel;
    }

    private void ConfigureGrid()
    {
        _usersGrid.DataSource = _usersSource;
        _usersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID", DataPropertyName = "Id", Width = 60 });
        _usersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Роль", DataPropertyName = "RoleName", Width = 140 });
        _usersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ФИО", DataPropertyName = "FullName", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        _usersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Email", DataPropertyName = "Email", Width = 180 });
        _usersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Логин", DataPropertyName = "Login", Width = 130 });
        _usersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Телефон", DataPropertyName = "Phone", Width = 150 });
        _usersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Дата", DataPropertyName = "CreatedAt", Width = 150, DefaultCellStyle = new DataGridViewCellStyle { Format = "g" } });
    }

    private void LoadUsers()
    {
        try
        {
            _usersSource.DataSource = _userRepository.GetAll();
        }
        catch (Exception exception)
        {
            Ui.ShowError(exception);
        }
    }

    private void EditSelected()
    {
        if (_usersSource.Current is not UserListItem user)
        {
            Ui.ShowInfo("Выберите пользователя.");
            return;
        }

        using var form = new UserEditForm(user);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            LoadUsers();
        }
    }
}
