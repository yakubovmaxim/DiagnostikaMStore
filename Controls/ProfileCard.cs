using DiagnostikaMStore.Models;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Controls;

internal sealed class ProfileCard : Panel
{
    private readonly CurrentUser _user;

    public event EventHandler? BackRequested;
    public event EventHandler? EditRequested;
    public event EventHandler? LogoutRequested;

    public ProfileCard(CurrentUser user)
    {
        _user = user;
        BorderStyle = BorderStyle.FixedSingle;
        Padding = new Padding(22);
        Size = new Size(520, 552);
        Tag = "surface-card";
        BuildLayout();
    }

    public void RefreshData()
    {
        Controls.Clear();
        BuildLayout();
        Ui.ApplyTheme(this);
    }

    private void BuildLayout()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 10
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

        var header = Ui.Header("Профиль пользователя");
        header.TextAlign = ContentAlignment.MiddleLeft;
        root.Controls.Add(header, 0, 0);

        root.Controls.Add(Row("ФИО", _user.FullName), 0, 1);
        root.Controls.Add(Row("Логин", _user.Login), 0, 2);
        root.Controls.Add(Row("Email", _user.Email), 0, 3);
        root.Controls.Add(Row("Телефон", _user.Phone), 0, 4);
        root.Controls.Add(Row("Роль", _user.RoleName), 0, 5);

        var editButton = Ui.Button("Редактировать данные");
        editButton.Margin = new Padding(0, 0, 0, 6);
        editButton.Click += (_, _) => EditRequested?.Invoke(this, EventArgs.Empty);
        root.Controls.Add(editButton, 0, 7);

        var backButton = Ui.BackButton("Назад");
        backButton.DialogResult = DialogResult.None;
        backButton.Margin = new Padding(0, 3, 0, 3);
        backButton.Click += (_, _) => BackRequested?.Invoke(this, EventArgs.Empty);
        root.Controls.Add(backButton, 0, 8);

        var logoutButton = Ui.Button("Выйти из аккаунта", ButtonKind.Danger);
        logoutButton.Margin = new Padding(0, 6, 0, 0);
        logoutButton.Click += (_, _) => LogoutRequested?.Invoke(this, EventArgs.Empty);
        root.Controls.Add(logoutButton, 0, 9);

        Controls.Add(root);
    }

    private static Control Row(string caption, string value)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 4, 0, 4),
            Padding = new Padding(12, 0, 12, 0),
            Tag = "profile-row"
        };

        var accent = new Panel
        {
            Tag = "accent"
        };

        var captionLabel = new Label
        {
            AutoSize = false,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = Ui.MutedText,
            Tag = "muted",
            Text = caption,
            TextAlign = ContentAlignment.MiddleLeft
        };

        var valueLabel = new Label
        {
            AutoSize = false,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = Ui.Text,
            Text = string.IsNullOrWhiteSpace(value) ? "-" : value,
            TextAlign = ContentAlignment.MiddleLeft
        };

        panel.Controls.Add(accent);
        panel.Controls.Add(captionLabel);
        panel.Controls.Add(valueLabel);

        void ArrangeRow()
        {
            var height = Math.Max(1, panel.ClientSize.Height);
            accent.Location = new Point(12, 10);
            accent.Size = new Size(4, Math.Max(8, height - 20));

            captionLabel.Location = new Point(28, 0);
            captionLabel.Size = new Size(108, height);

            valueLabel.Location = new Point(150, 0);
            valueLabel.Size = new Size(Math.Max(40, panel.ClientSize.Width - 162), height);
        }

        panel.Layout += (_, _) => ArrangeRow();
        ArrangeRow();

        return panel;
    }
}
