using System.Drawing.Drawing2D;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Controls;

internal sealed class GlassPanel : Panel
{
    public GlassPanel()
    {
        DoubleBuffered = true;
        BackColor = Color.Transparent;
        Padding = new Padding(18);
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.UserPaint,
            true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var bounds = ClientRectangle;
        bounds.Width -= 1;
        bounds.Height -= 1;

        using var path = RoundedRect(bounds, 18);
        using var fill = new LinearGradientBrush(
            bounds,
            Ui.IsDark ? Color.FromArgb(235, 32, 32, 36) : Color.FromArgb(245, 255, 255, 255),
            Ui.IsDark ? Color.FromArgb(205, 16, 16, 20) : Color.FromArgb(224, 238, 240, 244),
            LinearGradientMode.ForwardDiagonal);
        e.Graphics.FillPath(fill, path);

        using var shinePath = RoundedRect(new Rectangle(8, 8, Math.Max(0, Width - 18), Math.Max(0, Height / 3)), 16);
        using var shine = new LinearGradientBrush(
            shinePath.GetBounds(),
            Ui.IsDark ? Color.FromArgb(88, Color.White) : Color.FromArgb(160, Color.White),
            Ui.IsDark ? Color.FromArgb(8, Color.White) : Color.FromArgb(45, Color.White),
            LinearGradientMode.Vertical);
        e.Graphics.FillPath(shine, shinePath);

        using var border = new Pen(Ui.IsDark ? Color.FromArgb(170, Ui.Gold) : Color.FromArgb(120, 190, 190, 190), 1.3F);
        e.Graphics.DrawPath(border, path);
    }

    private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
    {
        var diameter = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
