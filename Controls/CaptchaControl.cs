using DiagnostikaMStore.Utilities;

namespace DiagnostikaMStore.Controls;

internal sealed class CaptchaControl : UserControl
{
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    private readonly Label _questionLabel = new();
    private readonly TextBox _answerBox = new();
    private readonly Button _refreshButton = new();
    private readonly Random _random = new();
    private string _code = string.Empty;

    public CaptchaControl()
    {
        Dock = DockStyle.Fill;
        Height = 34;
        MinimumSize = new Size(240, 34);

        var layout = new TableLayoutPanel
        {
            ColumnCount = 3,
            Dock = DockStyle.Fill
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42));

        _questionLabel.Dock = DockStyle.Fill;
        _questionLabel.BackColor = Color.FromArgb(28, 28, 32);
        _questionLabel.BorderStyle = BorderStyle.FixedSingle;
        _questionLabel.Font = new Font("Consolas", 14F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
        _questionLabel.ForeColor = Ui.Gold;
        _questionLabel.Margin = new Padding(0, 3, 8, 3);
        _questionLabel.Tag = "gold";
        _questionLabel.TextAlign = ContentAlignment.MiddleCenter;

        _answerBox.Dock = DockStyle.Fill;
        _answerBox.BackColor = Color.FromArgb(255, 252, 235);
        _answerBox.BorderStyle = BorderStyle.FixedSingle;
        _answerBox.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
        _answerBox.ForeColor = Ui.Ink;
        _answerBox.Margin = new Padding(0, 3, 6, 3);

        _refreshButton.Dock = DockStyle.Fill;
        _refreshButton.Text = "\u21BB";
        _refreshButton.FlatStyle = FlatStyle.Flat;
        _refreshButton.UseVisualStyleBackColor = false;
        Ui.ApplyButtonKind(_refreshButton, ButtonKind.Secondary);
        _refreshButton.Click += (_, _) => Reset();

        layout.Controls.Add(_questionLabel, 0, 0);
        layout.Controls.Add(_answerBox, 1, 0);
        layout.Controls.Add(_refreshButton, 2, 0);
        Controls.Add(layout);

        Reset();
    }

    public bool IsValid()
    {
        return string.Equals(_answerBox.Text.Trim(), _code, StringComparison.OrdinalIgnoreCase);
    }

    public void Reset()
    {
        _code = new string(Enumerable
            .Range(0, 5)
            .Select(_ => Alphabet[_random.Next(Alphabet.Length)])
            .ToArray());
        _questionLabel.Text = _code;
        _answerBox.Clear();
    }
}
