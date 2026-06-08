using DiagnostikaMStore.Data;
using DiagnostikaMStore.Models;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Forms;

internal sealed class ProfileEditForm : Form
{
    private readonly CurrentUser _user;
    private readonly UserRepository _userRepository = new();
    private readonly TextBox _fullNameBox = Ui.TextBox();
    private readonly TextBox _emailBox = Ui.TextBox();
    private readonly TextBox _loginBox = Ui.TextBox();
    private readonly TextBox _phoneBox = Ui.TextBox();
    private readonly Label _errorLabel = new();

    public ProfileEditForm(CurrentUser user)
    {
        _user = user;
        Ui.ConfigureForm(this, "Редактирование профиля", 560, 470);
        BuildLayout();
        FillFields();
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
            ColumnCount = 1,
            RowCount = 8
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        root.Controls.Add(Ui.Header("Редактирование профиля"), 0, 0);
        root.Controls.Add(Field("ФИО", _fullNameBox), 0, 1);
        root.Controls.Add(Field("Email", _emailBox), 0, 2);
        root.Controls.Add(Field("Логин", _loginBox), 0, 3);
        root.Controls.Add(Field("Телефон", _phoneBox), 0, 4);

        _errorLabel.Dock = DockStyle.Fill;
        _errorLabel.ForeColor = Color.Firebrick;
        _errorLabel.TextAlign = ContentAlignment.MiddleLeft;
        root.Controls.Add(_errorLabel, 0, 5);

        var actions = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2
        };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));

        var saveButton = Ui.Button("Сохранить");
        saveButton.Margin = new Padding(0, 4, 4, 4);
        saveButton.Click += (_, _) => Save();
        actions.Controls.Add(saveButton, 0, 0);

        var backButton = Ui.BackButton();
        backButton.Margin = new Padding(4, 4, 0, 4);
        backButton.Click += (_, _) => Close();
        actions.Controls.Add(backButton, 1, 0);
        root.Controls.Add(actions, 0, 6);

        Controls.Add(root);
        AcceptButton = saveButton;
        CancelButton = backButton;
    }

    private void FillFields()
    {
        _fullNameBox.Text = _user.FullName;
        _emailBox.Text = _user.Email;
        _loginBox.Text = _user.Login;
        _phoneBox.Text = _user.Phone;
    }

    private void Save()
    {
        _errorLabel.Text = string.Empty;
        var fullName = _fullNameBox.Text.Trim();
        var email = _emailBox.Text.Trim();
        var login = _loginBox.Text.Trim();
        var phone = _phoneBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(fullName) ||
            string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(login) ||
            string.IsNullOrWhiteSpace(phone))
        {
            _errorLabel.Text = "Заполните все поля.";
            return;
        }

        if (login.Length < 5)
        {
            _errorLabel.Text = "Логин должен содержать минимум 5 символов.";
            return;
        }

        try
        {
            _userRepository.UpdateProfile(_user, fullName, email, login, phone);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception exception)
        {
            _errorLabel.Text = exception.Message;
        }
    }

    private static Control Field(string caption, Control editor)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1
        };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
            Text = caption,
            TextAlign = ContentAlignment.BottomLeft
        }, 0, 0);
        panel.Controls.Add(editor, 0, 1);
        return panel;
    }
}
