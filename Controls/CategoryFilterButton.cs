using System.ComponentModel;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Controls;

internal sealed class CategoryFilterButton : Button
{
    private string _categoryName = "Все категории";

    [DefaultValue("Все категории")]
    public string CategoryName
    {
        get => _categoryName;
        set
        {
            _categoryName = value;
            Invalidate();
        }
    }

    public CategoryFilterButton()
    {
        Cursor = Cursors.Hand;
        Dock = DockStyle.Fill;
        FlatStyle = FlatStyle.Flat;
        Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        UseVisualStyleBackColor = false;
        Text = string.Empty;
        Ui.ApplyButtonKind(this, ButtonKind.Primary);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        var textRectangle = new Rectangle(14, 0, Math.Max(1, Width - 50), Height);
        TextRenderer.DrawText(
            e.Graphics,
            $"Категория: {_categoryName}",
            Font,
            textRectangle,
            ForeColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        var arrowRectangle = new Rectangle(Math.Max(0, Width - 36), 0, 24, Height);
        TextRenderer.DrawText(
            e.Graphics,
            "\u25BC",
            new Font("Segoe UI Symbol", 9F, FontStyle.Bold, GraphicsUnit.Point),
            arrowRectangle,
            ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}
