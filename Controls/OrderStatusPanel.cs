using DiagnostikaMStore.Models;
using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Controls;

internal sealed class OrderStatusPanel : Control
{
    private static readonly string[] Stages =
    [
        "Новый",
        "Подтвержден",
        "Менеджер",
        "Сборка",
        "Собран",
        "Доставка",
        "Доставлен"
    ];

    private Order? _order;

    public OrderStatusPanel()
    {
        DoubleBuffered = true;
        Dock = DockStyle.Fill;
        Margin = new Padding(0, 4, 0, 6);
    }

    public void SetOrder(Order? order)
    {
        _order = order;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        if (_order is null)
        {
            using var emptyFont = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            TextRenderer.DrawText(
                e.Graphics,
                "Выберите заказ, чтобы увидеть этап выполнения.",
                emptyFont,
                ClientRectangle,
                Ui.MutedText,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            return;
        }

        using var titleFont = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        using var textFont = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
        var title = $"Заказ №{_order.Id}: {_order.Status}";
        TextRenderer.DrawText(e.Graphics, title, titleFont, new Point(0, 0), OrderStatusUi.BackColor(_order.Status));
        TextRenderer.DrawText(
            e.Graphics,
            OrderStatusUi.Description(_order.Status),
            textFont,
            new Point(170, 1),
            Ui.MutedText);

        var progress = OrderStatusUi.ProgressIndex(_order.Status);
        var canceled = string.Equals(_order.Status, "Отменен", StringComparison.OrdinalIgnoreCase);
        var top = 27;
        var gap = 6;
        var width = Math.Max(74, (ClientSize.Width - gap * (Stages.Length - 1)) / Stages.Length);

        if (canceled)
        {
            var rectangle = new Rectangle(0, top, ClientSize.Width, 26);
            using var brush = new SolidBrush(OrderStatusUi.BackColor("Отменен"));
            e.Graphics.FillRectangle(brush, rectangle);
            TextRenderer.DrawText(
                e.Graphics,
                "Заказ отменен",
                titleFont,
                rectangle,
                Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        for (var index = 0; index < Stages.Length; index++)
        {
            var rectangle = new Rectangle(index * (width + gap), top, width, 26);
            var isActive = !canceled && index <= progress;
            var background = isActive
                ? StageColor(index)
                : Ui.IsDark
                    ? Color.FromArgb(38, 38, 44)
                    : Color.FromArgb(235, 235, 235);
            var foreground = isActive ? OrderStatusUi.ForeColor(_order.Status == "Новый" && index == 0 ? "Новый" : Stages[index]) : Ui.MutedText;

            using var brush = new SolidBrush(background);
            e.Graphics.FillRectangle(brush, rectangle);
            TextRenderer.DrawText(
                e.Graphics,
                Stages[index],
                textFont,
                rectangle,
                foreground,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

    }

    private static Color StageColor(int index)
    {
        return index switch
        {
            0 => OrderStatusUi.BackColor("Новый"),
            1 => OrderStatusUi.BackColor("Подтвержден"),
            2 => OrderStatusUi.BackColor("Принят менеджером"),
            3 => OrderStatusUi.BackColor("Сборка заказа"),
            4 => OrderStatusUi.BackColor("Собран"),
            5 => OrderStatusUi.BackColor("В доставке"),
            _ => OrderStatusUi.BackColor("Доставлен")
        };
    }
}
