namespace DiagnostikaMStore.Utilities;

internal static class OrderStatusUi
{
    public static readonly string[] AvailableStatuses =
    [
        "Новый",
        "Подтвержден",
        "Принят менеджером",
        "Передан на сборку",
        "Сборка заказа",
        "Собран",
        "В доставке",
        "Доставлен",
        "Отменен"
    ];

    public static int ProgressIndex(string status)
    {
        return status switch
        {
            "Новый" => 0,
            "Подтвержден" => 1,
            "Принят менеджером" => 2,
            "Передан на сборку" => 3,
            "Сборка заказа" => 3,
            "Собран" => 4,
            "В доставке" => 5,
            "Доставлен" => 6,
            _ => -1
        };
    }

    public static string Description(string status)
    {
        return status switch
        {
            "Новый" => "Заказ создан и ожидает подтверждения.",
            "Подтвержден" => "Заказ подтвержден администратором.",
            "Принят менеджером" => "Менеджер заказов начал обработку.",
            "Передан на сборку" => "Заказ передан сотруднику склада.",
            "Сборка заказа" => "Сборщик комплектует заказ.",
            "Собран" => "Заказ собран и ожидает курьера.",
            "В доставке" => "Курьер доставляет заказ получателю.",
            "Доставлен" => "Заказ доставлен получателю.",
            "Отменен" => "Заказ отменен.",
            _ => "Статус заказа обновляется."
        };
    }

    public static Color BackColor(string status)
    {
        return status switch
        {
            "Новый" => Color.FromArgb(235, 181, 52),
            "Подтвержден" => Color.FromArgb(74, 144, 226),
            "Принят менеджером" => Color.FromArgb(116, 92, 173),
            "Передан на сборку" => Color.FromArgb(191, 123, 44),
            "Сборка заказа" => Color.FromArgb(168, 105, 44),
            "Собран" => Color.FromArgb(45, 142, 142),
            "В доставке" => Color.FromArgb(44, 118, 163),
            "Доставлен" => Color.FromArgb(56, 142, 86),
            "Отменен" => Color.FromArgb(177, 52, 61),
            _ => Ui.Border
        };
    }

    public static Color ForeColor(string status)
    {
        return status == "Новый" ? Ui.Ink : Color.White;
    }

    public static void FormatStatusCell(DataGridViewCellFormattingEventArgs e)
    {
        if (e.Value is not string status)
        {
            return;
        }

        var cellStyle = e.CellStyle ?? new DataGridViewCellStyle();
        cellStyle.BackColor = BackColor(status);
        cellStyle.ForeColor = ForeColor(status);
        cellStyle.SelectionBackColor = BackColor(status);
        cellStyle.SelectionForeColor = ForeColor(status);
        e.CellStyle = cellStyle;
    }
}
