using DiagnostikaMStore.Controls;

namespace DiagnostikaMStore.Utilities;

internal enum ButtonKind
{
    Primary,
    Secondary,
    Danger
}

internal enum AppTheme
{
    Light,
    Dark
}

internal static class Ui
{
    private static readonly Icon? ApplicationIcon = LoadApplicationIcon();

    public static AppTheme Theme { get; private set; } = AppTheme.Light;

    public static bool IsDark => Theme == AppTheme.Dark;

    public static Color Ink => IsDark ? Color.FromArgb(8, 8, 10) : Color.FromArgb(18, 18, 20);
    public static Color Black => Color.FromArgb(18, 18, 20);
    public static Color Glass => IsDark ? Color.FromArgb(31, 31, 36) : Color.FromArgb(255, 255, 255);
    public static Color GlassSoft => IsDark ? Color.FromArgb(45, 45, 52) : Color.FromArgb(245, 247, 250);
    public static Color Gold => IsDark ? Color.FromArgb(245, 196, 66) : Color.FromArgb(202, 148, 35);
    public static Color GoldDark => IsDark ? Color.FromArgb(190, 142, 32) : Color.FromArgb(160, 112, 22);
    public static Color Wine => IsDark ? Color.FromArgb(120, 32, 38) : Color.FromArgb(174, 42, 48);
    public static Color WineDark => IsDark ? Color.FromArgb(82, 18, 24) : Color.FromArgb(126, 27, 32);
    public static Color Surface => IsDark ? Color.FromArgb(11, 11, 14) : Color.FromArgb(250, 250, 250);
    public static Color PanelColor => IsDark ? Color.FromArgb(25, 25, 30) : Color.White;
    public static Color Border => IsDark ? Color.FromArgb(83, 72, 48) : Color.FromArgb(218, 218, 218);
    public static Color Text => IsDark ? Color.FromArgb(248, 244, 232) : Color.FromArgb(24, 24, 28);
    public static Color MutedText => IsDark ? Color.FromArgb(192, 184, 164) : Color.FromArgb(98, 98, 106);
    public static Color FieldBack => IsDark ? Color.FromArgb(255, 252, 235) : Color.White;
    public static Color FieldText => Color.FromArgb(18, 18, 20);
    public static Color HeaderBack => IsDark ? Color.FromArgb(6, 6, 8) : Color.FromArgb(28, 28, 32);
    public static Color RowBack => IsDark ? Color.FromArgb(26, 26, 31) : Color.White;
    public static Color AltRowBack => IsDark ? Color.FromArgb(34, 34, 40) : Color.FromArgb(247, 247, 247);

    public static Color Navy => IsDark ? Black : Color.FromArgb(18, 18, 20);
    public static Color Blue => Gold;
    public static Color BlueDark => GoldDark;
    public static Color Red => Wine;
    public static Color RedDark => WineDark;

    public static void ConfigureForm(Form form, string title, int width, int height)
    {
        form.Text = title;
        form.Icon = ApplicationIcon;
        form.StartPosition = FormStartPosition.CenterScreen;
        form.MinimumSize = new Size(width, height);
        form.Size = new Size(width, height);
        form.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        form.FormBorderStyle = FormBorderStyle.FixedSingle;
        form.MaximizeBox = false;
        form.Load += (_, _) =>
        {
            ApplyTheme(form);
        };
    }

    public static Label Header(string text) => new()
    {
        Text = text,
        Dock = DockStyle.Top,
        Height = 42,
        Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point),
        ForeColor = Gold,
        Tag = "header",
        TextAlign = ContentAlignment.MiddleLeft
    };

    public static TextBox TextBox(bool password = false, bool multiline = false) => new()
    {
        Dock = DockStyle.Fill,
        UseSystemPasswordChar = password,
        Multiline = multiline,
        ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None,
        BorderStyle = BorderStyle.FixedSingle,
        BackColor = FieldBack,
        ForeColor = FieldText
    };

    public static Button Button(string text, ButtonKind kind = ButtonKind.Primary)
    {
        var button = new Button
        {
            Text = text,
            Dock = DockStyle.Fill,
            Height = 36,
            Cursor = Cursors.Hand,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
            Tag = kind,
            UseVisualStyleBackColor = false
        };

        button.FlatAppearance.BorderSize = 1;
        ApplyButtonKind(button, kind);
        return button;
    }

    public static Button IconButton(string text)
    {
        var button = Button(text, ButtonKind.Secondary);
        button.Font = new Font("Segoe UI Symbol", 15F, FontStyle.Bold, GraphicsUnit.Point);
        button.TextAlign = ContentAlignment.MiddleCenter;
        return button;
    }

    public static Button ThemeToggleButton()
    {
        var button = new ThemeIconButton
        {
            Cursor = Cursors.Hand,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Symbol", 14F, FontStyle.Regular, GraphicsUnit.Point),
            Text = string.Empty,
            TextAlign = ContentAlignment.MiddleCenter,
            UseVisualStyleBackColor = false
        };
        button.Anchor = AnchorStyles.None;
        button.Dock = DockStyle.None;
        button.Margin = new Padding(0);
        button.Padding = new Padding(0);
        button.Size = new Size(40, 40);
        button.Tag = "theme-toggle";
        button.Click += (_, _) => ToggleTheme();
        ApplyThemeToggleStyle(button);
        return button;
    }

    public static Button BackButton(string text = "Назад")
    {
        var button = Button(text, ButtonKind.Secondary);
        button.DialogResult = DialogResult.Cancel;
        return button;
    }

    public static DataGridView Grid()
    {
        var grid = new DataGridView
        {
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToOrderColumns = false,
            AllowUserToResizeColumns = false,
            AllowUserToResizeRows = false,
            AutoGenerateColumns = false,
            BorderStyle = BorderStyle.None,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            Dock = DockStyle.Fill,
            EnableHeadersVisualStyles = false,
            MultiSelect = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing,
            RowTemplate = { Height = 30 },
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };

        grid.ColumnAdded += (_, e) => LockGridColumn(e.Column);
        ApplyGridTheme(grid);
        return grid;
    }

    public static void ShowError(Exception exception)
    {
        MessageBox.Show(exception.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public static void ShowInfo(string message)
    {
        MessageBox.Show(message, "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public static void ToggleTheme()
    {
        Theme = IsDark ? AppTheme.Light : AppTheme.Dark;

        foreach (Form form in Application.OpenForms)
        {
            ApplyTheme(form);
            form.Invalidate(true);
        }
    }

    public static void ApplyTheme(Control root)
    {
        ApplyControlTheme(root);

        foreach (Control control in root.Controls)
        {
            ApplyTheme(control);
        }
    }

    private static void ApplyControlTheme(Control control)
    {
        switch (control)
        {
            case Form form:
                form.BackColor = Surface;
                form.ForeColor = Text;
                break;
            case GlassPanel glass:
                glass.ForeColor = Text;
                glass.Invalidate();
                break;
            case ToggleSwitch toggle:
                toggle.Invalidate();
                break;
            case BrandLogoControl logo:
                logo.Invalidate();
                break;
            case HomePageControl homePage:
                homePage.BackColor = Surface;
                homePage.ForeColor = Text;
                break;
            case OrderStatusPanel statusPanel:
                statusPanel.BackColor = Surface;
                statusPanel.ForeColor = Text;
                statusPanel.Invalidate();
                break;
            case Button button when Equals(button.Tag, "theme-toggle"):
                ApplyThemeToggleStyle(button);
                break;
            case CategoryFilterButton categoryButton:
                ApplyButtonKind(categoryButton, ButtonKind.Primary);
                categoryButton.Invalidate();
                break;
            case Button button when button.Tag is ButtonKind kind:
                ApplyButtonKind(button, kind);
                break;
            case DataGridView grid:
                ApplyGridTheme(grid);
                break;
            case Panel panel when Equals(panel.Tag, "accent"):
                panel.BackColor = Gold;
                panel.ForeColor = Ink;
                break;
            case Panel panel when Equals(panel.Tag, "surface-card"):
                panel.BackColor = PanelColor;
                panel.ForeColor = Text;
                break;
            case Panel panel when Equals(panel.Tag, "profile-row"):
                panel.BackColor = IsDark ? Color.FromArgb(34, 34, 40) : Color.FromArgb(246, 246, 246);
                panel.ForeColor = Text;
                break;
            case Panel panel when Equals(panel.Tag, "product-card"):
                panel.BackColor = PanelColor;
                panel.ForeColor = Text;
                break;
            case Panel panel when Equals(panel.Tag, "product-card-selected"):
                panel.BackColor = IsDark ? Color.FromArgb(55, 49, 34) : Color.FromArgb(255, 249, 225);
                panel.ForeColor = Text;
                break;
            case Panel panel when Equals(panel.Tag, "product-card-selection"):
                panel.BackColor = Border;
                break;
            case Panel panel when Equals(panel.Tag, "home-hero"):
                panel.BackColor = IsDark ? Color.FromArgb(18, 18, 22) : Color.FromArgb(28, 28, 32);
                panel.ForeColor = Color.White;
                break;
            case Panel panel when Equals(panel.Tag, "home-card"):
                panel.BackColor = PanelColor;
                panel.ForeColor = Text;
                break;
            case Panel panel when Equals(panel.Tag, "home-band"):
                panel.BackColor = IsDark ? Color.FromArgb(36, 34, 27) : Color.FromArgb(255, 248, 224);
                panel.ForeColor = Text;
                break;
            case TableLayoutPanel panel when Equals(panel.Tag, "profile-row"):
                panel.BackColor = IsDark ? Color.FromArgb(34, 34, 40) : Color.FromArgb(246, 246, 246);
                panel.ForeColor = Text;
                break;
            case TableLayoutPanel or Panel or SplitContainer:
                control.BackColor = IsInsideGlass(control)
                    ? Color.Transparent
                    : IsInsideProductCard(control)
                        ? Color.Transparent
                    : IsInsideHomeSection(control)
                        ? Color.Transparent
                    : IsInsideSurfaceCard(control)
                        ? PanelColor
                        : Surface;
                control.ForeColor = Text;
                break;
            case Label label when Equals(label.Tag, "cart-badge"):
                label.BackColor = Wine;
                label.ForeColor = Color.White;
                break;
            case Label label:
                label.ForeColor = Equals(label.Tag, "header")
                    ? Gold
                    : Equals(label.Tag, "gold")
                        ? Gold
                    : Equals(label.Tag, "hero-title")
                        ? Gold
                    : Equals(label.Tag, "hero-text")
                        ? Color.FromArgb(232, 232, 232)
                    : Equals(label.Tag, "muted")
                        ? MutedText
                    : label.ForeColor == Color.Firebrick
                        ? Wine
                        : Text;
                break;
            case TextBox textBox:
                textBox.BackColor = FieldBack;
                textBox.ForeColor = FieldText;
                textBox.BorderStyle = BorderStyle.FixedSingle;
                break;
            case ComboBox comboBox:
                comboBox.BackColor = FieldBack;
                comboBox.ForeColor = FieldText;
                comboBox.FlatStyle = FlatStyle.Flat;
                break;
            case NumericUpDown numeric:
                numeric.BackColor = FieldBack;
                numeric.ForeColor = FieldText;
                break;
            case PictureBox pictureBox:
                pictureBox.BackColor = IsDark ? Color.FromArgb(246, 240, 220) : Color.White;
                break;
        }
    }

    private static bool IsInsideGlass(Control control)
    {
        for (var parent = control.Parent; parent is not null; parent = parent.Parent)
        {
            if (parent is GlassPanel)
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsInsideSurfaceCard(Control control)
    {
        for (var parent = control.Parent; parent is not null; parent = parent.Parent)
        {
            if (Equals(parent.Tag, "surface-card"))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsInsideProductCard(Control control)
    {
        for (var parent = control.Parent; parent is not null; parent = parent.Parent)
        {
            if (Equals(parent.Tag, "product-card") || Equals(parent.Tag, "product-card-selected"))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsInsideHomeSection(Control control)
    {
        for (var parent = control.Parent; parent is not null; parent = parent.Parent)
        {
            if (Equals(parent.Tag, "home-hero") ||
                Equals(parent.Tag, "home-card") ||
                Equals(parent.Tag, "home-band"))
            {
                return true;
            }
        }

        return false;
    }

    private static void ApplyThemeToggleStyle(Button button)
    {
        if (button is ThemeIconButton themeIconButton)
        {
            themeIconButton.IconText = IsDark ? "\u2600" : "\u263E";
        }
        else
        {
            button.Text = IsDark ? "\u2600" : "\u263E";
        }

        button.BackColor = Gold;
        button.ForeColor = Ink;
        button.FlatAppearance.BorderColor = GoldDark;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.MouseOverBackColor = IsDark ? Color.FromArgb(255, 216, 88) : Color.FromArgb(232, 177, 48);
        button.FlatAppearance.MouseDownBackColor = GoldDark;
    }

    private static void ApplyGridTheme(DataGridView grid)
    {
        foreach (DataGridViewColumn column in grid.Columns)
        {
            LockGridColumn(column);
        }

        grid.BackgroundColor = PanelColor;
        grid.GridColor = IsDark ? Color.FromArgb(64, 58, 44) : Color.FromArgb(224, 224, 224);
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = HeaderBack,
            ForeColor = IsDark ? Gold : Color.White,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point),
            SelectionBackColor = HeaderBack,
            SelectionForeColor = IsDark ? Gold : Color.White
        };
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = RowBack,
            ForeColor = Text,
            SelectionBackColor = Gold,
            SelectionForeColor = Ink
        };
        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = AltRowBack,
            ForeColor = Text,
            SelectionBackColor = Gold,
            SelectionForeColor = Ink
        };
    }

    private static void LockGridColumn(DataGridViewColumn column)
    {
        column.Resizable = DataGridViewTriState.False;
        column.SortMode = DataGridViewColumnSortMode.NotSortable;
    }

    public static void ApplyButtonKind(Button button, ButtonKind kind)
    {
        switch (kind)
        {
            case ButtonKind.Secondary:
                button.BackColor = IsDark ? Color.FromArgb(24, 24, 29) : Color.White;
                button.ForeColor = IsDark ? Gold : Ink;
                button.FlatAppearance.BorderColor = IsDark ? Color.FromArgb(120, Gold) : Border;
                button.FlatAppearance.MouseOverBackColor = IsDark ? Color.FromArgb(42, 42, 48) : Color.FromArgb(244, 244, 244);
                button.FlatAppearance.MouseDownBackColor = IsDark ? Color.FromArgb(55, 49, 34) : Color.FromArgb(232, 232, 232);
                break;
            case ButtonKind.Danger:
                button.BackColor = Wine;
                button.ForeColor = Color.White;
                button.FlatAppearance.BorderColor = WineDark;
                button.FlatAppearance.MouseOverBackColor = WineDark;
                button.FlatAppearance.MouseDownBackColor = WineDark;
                break;
            default:
                button.BackColor = Gold;
                button.ForeColor = Ink;
                button.FlatAppearance.BorderColor = GoldDark;
                button.FlatAppearance.MouseOverBackColor = IsDark ? Color.FromArgb(255, 216, 88) : Color.FromArgb(232, 177, 48);
                button.FlatAppearance.MouseDownBackColor = GoldDark;
                break;
        }
    }

    private static Icon? LoadApplicationIcon()
    {
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "Assets", "Brand", "tsnk.ico"),
            Path.Combine(Environment.CurrentDirectory, "Assets", "Brand", "tsnk.ico")
        };
        var path = candidates.FirstOrDefault(File.Exists);
        if (path is null)
        {
            return null;
        }

        using var stream = File.OpenRead(path);
        using var icon = new Icon(stream);
        return (Icon)icon.Clone();
    }
}
