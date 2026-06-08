using System.ComponentModel;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Controls;

internal sealed class ToggleSwitch : Control
{
    private bool _checked;

    public event EventHandler? CheckedChanged;

    [DefaultValue(false)]
    public bool Checked
    {
        get => _checked;
        set
        {
            if (_checked == value)
            {
                return;
            }

            _checked = value;
            Invalidate();
            CheckedChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public ToggleSwitch()
    {
        Cursor = Cursors.Hand;
        DoubleBuffered = true;
        Size = new Size(54, 28);
    }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        Checked = !Checked;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        var track = new Rectangle(0, 0, Width - 1, Height - 1);
        var radius = Math.Max(1, Height - 1);
        using var path = RoundedRectangle(track, radius);
        using var trackBrush = new SolidBrush(Checked ? Ui.Gold : Ui.Border);
        using var borderPen = new Pen(Checked ? Ui.GoldDark : Ui.MutedText);
        e.Graphics.FillPath(trackBrush, path);
        e.Graphics.DrawPath(borderPen, path);

        var knobSize = Math.Max(12, Height - 8);
        var knobX = Checked ? Width - knobSize - 4 : 4;
        using var knobBrush = new SolidBrush(Color.White);
        e.Graphics.FillEllipse(knobBrush, knobX, 4, knobSize, knobSize);
    }

    private static System.Drawing.Drawing2D.GraphicsPath RoundedRectangle(Rectangle rectangle, int radius)
    {
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        var diameter = radius;
        var arc = new Rectangle(rectangle.X, rectangle.Y, diameter, diameter);

        path.AddArc(arc, 180, 90);
        arc.X = rectangle.Right - diameter;
        path.AddArc(arc, 270, 90);
        arc.Y = rectangle.Bottom - diameter;
        path.AddArc(arc, 0, 90);
        arc.X = rectangle.Left;
        path.AddArc(arc, 90, 90);
        path.CloseFigure();
        return path;
    }
}
