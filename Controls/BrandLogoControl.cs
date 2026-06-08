using System.ComponentModel;

namespace DiagnostikaMStore.Controls;

internal sealed class BrandLogoControl : Control
{
    private readonly Image? _logo;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool CenterContent { get; set; }

    public BrandLogoControl()
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        DoubleBuffered = true;
        Size = new Size(220, 54);
        _logo = LoadLogo();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _logo?.Dispose();
        }

        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (_logo is null)
        {
            return;
        }

        e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        var availableHeight = Math.Max(24, Height - 10);
        var availableWidth = Math.Max(80, Width - 8);
        var scale = Math.Min(
            availableWidth / (float)_logo.Width,
            availableHeight / (float)_logo.Height);
        var width = Math.Max(1, (int)Math.Round(_logo.Width * scale));
        var height = Math.Max(1, (int)Math.Round(_logo.Height * scale));
        var left = CenterContent ? Math.Max(0, (Width - width - 12) / 2) : 0;
        var top = (Height - height) / 2;
        var background = new Rectangle(left, Math.Max(0, top - 4), width + 12, Math.Min(Height, height + 8));

        using var backgroundBrush = new SolidBrush(Color.FromArgb(252, 252, 252));
        using var borderPen = new Pen(Color.FromArgb(218, 218, 218));
        e.Graphics.FillRectangle(backgroundBrush, background);
        e.Graphics.DrawRectangle(borderPen, background);
        e.Graphics.DrawImage(_logo, new Rectangle(left + 4, top, width, height));
    }

    private static Image? LoadLogo()
    {
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "Assets", "Brand", "tsnk-logo.png"),
            Path.Combine(Environment.CurrentDirectory, "Assets", "Brand", "tsnk-logo.png")
        };
        var path = candidates.FirstOrDefault(File.Exists);
        if (path is null)
        {
            return null;
        }

        using var stream = File.OpenRead(path);
        using var image = Image.FromStream(stream);
        return new Bitmap(image);
    }
}
