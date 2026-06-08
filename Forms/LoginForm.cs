using DiagnostikaMStore.Controls;
using DiagnostikaMStore.Data;
using DiagnostikaMStore.Models;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Forms;

internal sealed class LoginForm : Form
{
    private readonly AuthRepository _authRepository = new();
    private readonly TextBox _loginBox = Ui.TextBox();
    private readonly TextBox _passwordBox = Ui.TextBox(password: true);
    private readonly CaptchaControl _captcha = new();
    private readonly Label _errorLabel = new();
    private readonly Panel _accountButtonsPanel = new();
    private int _logoClickCount;

    public LoginForm()
    {
        Ui.ConfigureForm(this, "Вход в систему", 720, 800);
        BuildLayout();
    }

    private void BuildLayout()
    {
        var outer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(44, 26, 44, 26),
            ColumnCount = 3,
            RowCount = 2
        };
        outer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        outer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 600));
        outer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        outer.RowStyles.Add(new RowStyle(SizeType.Absolute, 720));
        outer.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var card = new Panel
        {
            BorderStyle = BorderStyle.FixedSingle,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Padding = new Padding(22),
            Tag = "surface-card"
        };

        var container = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 13
        };
        container.RowStyles.Add(new RowStyle(SizeType.Absolute, 8));
        container.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));
        container.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
        container.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        container.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        container.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        container.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        container.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        container.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        container.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        container.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        container.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        container.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var accent = new Panel
        {
            BackColor = Ui.Blue,
            Dock = DockStyle.Fill,
            Tag = "accent"
        };
        container.Controls.Add(accent, 0, 0);

        var logo = new BrandLogoControl
        {
            Dock = DockStyle.Fill,
            CenterContent = true,
            Margin = new Padding(0),
            Tag = "brand-logo"
        };
        logo.Click += Logo_Click;
        container.Controls.Add(logo, 0, 1);

        container.Controls.Add(new Label
        {
            Text = "Интернет-магазин антитеррористического оборудования",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point),
            Tag = "gold",
            TextAlign = ContentAlignment.MiddleCenter
        }, 0, 2);

        container.Controls.Add(new Label
        {
            Text =
                "Desktop-приложение для просмотра каталога оборудования, оформления заказов " +
                "и контроля их выполнения сотрудниками компании.",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.7F, FontStyle.Regular, GraphicsUnit.Point),
            Tag = "muted",
            TextAlign = ContentAlignment.MiddleCenter
        }, 0, 3);

        container.Controls.Add(Field("Логин", _loginBox), 0, 4);
        container.Controls.Add(Field("Пароль", _passwordBox), 0, 5);
        container.Controls.Add(Field("Капча", _captcha), 0, 6);

        _errorLabel.Dock = DockStyle.Fill;
        _errorLabel.ForeColor = Color.Firebrick;
        _errorLabel.TextAlign = ContentAlignment.MiddleLeft;
        _errorLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        container.Controls.Add(_errorLabel, 0, 7);

        var loginButton = Ui.Button("Войти");
        loginButton.Click += LoginButton_Click;
        container.Controls.Add(loginButton, 0, 8);

        var registerButton = Ui.Button("Регистрация", ButtonKind.Secondary);
        registerButton.Click += (_, _) => OpenRegisterForm();
        container.Controls.Add(registerButton, 0, 9);

        var closeButton = Ui.Button("Закрыть", ButtonKind.Secondary);
        closeButton.Click += (_, _) => Close();
        container.Controls.Add(closeButton, 0, 10);
        container.Controls.Add(BuildAccountButtons(), 0, 11);

        card.Controls.Add(container);
        outer.Controls.Add(card, 1, 0);
        Controls.Add(outer);

        var themeButton = Ui.ThemeToggleButton();
        themeButton.Dock = DockStyle.None;
        themeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        themeButton.Location = new Point(ClientSize.Width - themeButton.Width - 14, 14);
        Controls.Add(themeButton);
        themeButton.BringToFront();

        AcceptButton = loginButton;
        CancelButton = closeButton;
    }

    private static Control Field(string label, Control editor)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.Controls.Add(new Label
        {
            Text = label,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
            TextAlign = ContentAlignment.BottomLeft
        }, 0, 0);

        editor.Margin = new Padding(0, 5, 0, 6);
        if (editor is TextBox textBox)
        {
            textBox.BackColor = Color.FromArgb(255, 252, 235);
            textBox.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            textBox.ForeColor = Ui.Ink;
            textBox.BorderStyle = BorderStyle.FixedSingle;
        }
        else
        {
            editor.BackColor = Color.Transparent;
            editor.ForeColor = Ui.Text;
        }

        panel.Controls.Add(editor, 0, 1);
        return panel;
    }

    private void LoginButton_Click(object? sender, EventArgs e)
    {
        _errorLabel.Text = string.Empty;

        if (string.IsNullOrWhiteSpace(_loginBox.Text) || string.IsNullOrWhiteSpace(_passwordBox.Text))
        {
            _errorLabel.Text = "Введите логин и пароль.";
            return;
        }

        if (!_captcha.IsValid())
        {
            _errorLabel.Text = "Капча введена неверно.";
            _captcha.Reset();
            return;
        }

        try
        {
            var user = _authRepository.Login(_loginBox.Text.Trim(), _passwordBox.Text);
            if (user is null)
            {
                _errorLabel.Text = "Неверный логин или пароль.";
                _captcha.Reset();
                return;
            }

            OpenMainForm(user);
        }
        catch (Exception exception)
        {
            Ui.ShowError(exception);
        }
    }

    private Control BuildAccountButtons()
    {
        _accountButtonsPanel.Dock = DockStyle.Fill;
        _accountButtonsPanel.Visible = false;
        AddAccountButton("U", "user01", 0);
        AddAccountButton("A", "admin", 58);
        AddAccountButton("M", "manager", 116);
        AddAccountButton("S", "picker", 174);
        AddAccountButton("C", "courier", 232);
        return _accountButtonsPanel;
    }

    private void AddAccountButton(string text, string login, int left)
    {
        var button = Ui.Button(text, ButtonKind.Secondary);
        button.Dock = DockStyle.None;
        button.Location = new Point(left, 5);
        button.Size = new Size(52, 30);
        button.Click += (_, _) => OpenAccount(login);
        _accountButtonsPanel.Controls.Add(button);
    }

    private void Logo_Click(object? sender, EventArgs e)
    {
        _logoClickCount++;
        if (_logoClickCount < 4)
        {
            return;
        }

        _logoClickCount = 0;
        _accountButtonsPanel.Visible = true;
    }

    private void OpenAccount(string login)
    {
        try
        {
            var user = _authRepository.GetByLogin(login);
            if (user is null)
            {
                _errorLabel.Text = "Учетная запись не найдена.";
                return;
            }

            OpenMainForm(user);
        }
        catch (Exception exception)
        {
            Ui.ShowError(exception);
        }
    }

    private void OpenMainForm(CurrentUser user)
    {
        using Form form = user.RoleId switch
        {
            RoleIds.Administrator => new AdminMainForm(user),
            RoleIds.User => new UserMainForm(user),
            RoleIds.OrderManager or RoleIds.Picker or RoleIds.Courier => new EmployeeOrdersForm(user),
            _ => throw new InvalidOperationException("Для роли пользователя не настроен рабочий интерфейс.")
        };
        Hide();
        form.ShowDialog(this);
        _passwordBox.Clear();
        _captcha.Reset();
        Show();
        _loginBox.Focus();
    }

    private void OpenRegisterForm()
    {
        using var registerForm = new RegisterForm();
        registerForm.ShowDialog(this);
        _captcha.Reset();
    }
}
