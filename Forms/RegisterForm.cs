using DiagnostikaMStore.Controls;
using DiagnostikaMStore.Data;
using DiagnostikaMStore.Models;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Forms;

internal sealed class RegisterForm : Form
{
    private readonly AuthRepository _authRepository = new();
    private readonly TextBox _fullNameBox = Ui.TextBox();
    private readonly TextBox _emailBox = Ui.TextBox();
    private readonly TextBox _phoneBox = Ui.TextBox();
    private readonly TextBox _loginBox = Ui.TextBox();
    private readonly TextBox _passwordBox = Ui.TextBox(password: true);
    private readonly TextBox _repeatPasswordBox = Ui.TextBox(password: true);
    private readonly CaptchaControl _captcha = new();
    private readonly Label _errorLabel = new();

    public RegisterForm()
    {
        Ui.ConfigureForm(this, "Регистрация пользователя", 560, 700);
        BuildLayout();
    }

    private void BuildLayout()
    {
        var container = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24),
            ColumnCount = 1,
            RowCount = 11
        };
        container.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
        for (var i = 0; i < 7; i++)
        {
            container.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        }
        container.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
        container.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        container.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        container.Controls.Add(Ui.Header("Регистрация"), 0, 0);
        container.Controls.Add(Field("ФИО", _fullNameBox), 0, 1);
        container.Controls.Add(Field("Email", _emailBox), 0, 2);
        container.Controls.Add(Field("Телефон", _phoneBox), 0, 3);
        container.Controls.Add(Field("Логин", _loginBox), 0, 4);
        container.Controls.Add(Field("Пароль", _passwordBox), 0, 5);
        container.Controls.Add(Field("Повтор пароля", _repeatPasswordBox), 0, 6);
        container.Controls.Add(Field("Капча", _captcha), 0, 7);

        _errorLabel.Dock = DockStyle.Fill;
        _errorLabel.ForeColor = Color.Firebrick;
        _errorLabel.TextAlign = ContentAlignment.MiddleLeft;
        container.Controls.Add(_errorLabel, 0, 8);

        var registerButton = Ui.Button("Зарегистрироваться");
        registerButton.Margin = new Padding(0, 5, 4, 5);
        registerButton.Click += RegisterButton_Click;

        var backButton = Ui.BackButton();
        backButton.Margin = new Padding(4, 5, 0, 5);
        backButton.Click += (_, _) => Close();

        var actions = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2
        };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        actions.Controls.Add(registerButton, 0, 0);
        actions.Controls.Add(backButton, 1, 0);
        container.Controls.Add(actions, 0, 9);

        Controls.Add(container);
        AcceptButton = registerButton;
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

    private void RegisterButton_Click(object? sender, EventArgs e)
    {
        _errorLabel.Text = string.Empty;
        var validationError = ValidateInput();
        if (!string.IsNullOrEmpty(validationError))
        {
            _errorLabel.Text = validationError;
            return;
        }

        try
        {
            if (_authRepository.LoginOrEmailExists(_loginBox.Text.Trim(), _emailBox.Text.Trim()))
            {
                _errorLabel.Text = "Пользователь с таким логином или email уже существует.";
                return;
            }

            _authRepository.Register(new RegisterRequest
            {
                FullName = _fullNameBox.Text.Trim(),
                Email = _emailBox.Text.Trim(),
                Phone = _phoneBox.Text.Trim(),
                Login = _loginBox.Text.Trim(),
                Password = _passwordBox.Text
            });

            Ui.ShowInfo("Регистрация выполнена. Теперь можно войти в систему.");
            Close();
        }
        catch (Exception exception)
        {
            Ui.ShowError(exception);
        }
    }

    private string ValidateInput()
    {
        if (string.IsNullOrWhiteSpace(_fullNameBox.Text) ||
            string.IsNullOrWhiteSpace(_emailBox.Text) ||
            string.IsNullOrWhiteSpace(_phoneBox.Text) ||
            string.IsNullOrWhiteSpace(_loginBox.Text) ||
            string.IsNullOrWhiteSpace(_passwordBox.Text))
        {
            return "Заполните все поля.";
        }

        if (_loginBox.Text.Trim().Length < 5)
        {
            return "Логин должен содержать минимум 5 символов.";
        }

        if (_passwordBox.Text.Length < 8)
        {
            return "Пароль должен содержать минимум 8 символов.";
        }

        if (!_passwordBox.Text.Any(char.IsLetter) || !_passwordBox.Text.Any(char.IsDigit))
        {
            return "Пароль должен содержать буквы и цифры.";
        }

        if (_passwordBox.Text != _repeatPasswordBox.Text)
        {
            return "Пароли не совпадают.";
        }

        if (!_captcha.IsValid())
        {
            _captcha.Reset();
            return "Капча введена неверно.";
        }

        return string.Empty;
    }
}
