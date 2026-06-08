namespace DiagnostikaMStore.Utilities;

internal static class AutoRefresh
{
    public static void EveryFiveSeconds(Form form, Action refresh)
    {
        var timer = new System.Windows.Forms.Timer
        {
            Interval = 5_000
        };
        timer.Tick += (_, _) =>
        {
            if (form.Visible && !form.IsDisposed)
            {
                refresh();
            }
        };
        form.FormClosed += (_, _) => timer.Dispose();
        timer.Start();
    }
}
