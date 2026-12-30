namespace ScientificCalculator;

public partial class Form1 : Form
{
    private readonly CalculatorEngine _engine = new();
    private TextBox _display = null!;
    private Label _expressionLabel = null!;
    private Label _modeLabel = null!;
    private Button _radButton = null!;
    private Button _degButton = null!;

    public Form1()
    {
        InitializeComponent();
        this.Text = "Scientific Calculator";
        this.ClientSize = new Size(497, 565);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.BackColor = Color.FromArgb(32, 32, 32);
        this.KeyPreview = true;
        this.KeyPress += Form1_KeyPress;
        this.KeyDown += Form1_KeyDown;
        InitializeCalculator();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Enter)
        {
            _engine.Equals();
            UpdateDisplay();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void Form1_KeyPress(object? sender, KeyPressEventArgs e)
    {
        if (char.IsDigit(e.KeyChar))
            _engine.InputDigit(e.KeyChar.ToString());
        else if (e.KeyChar is '.' or ',')
            _engine.InputDecimal();
        else if (e.KeyChar is '+' or '-' or '*' or '/' or '^')
            _engine.SetOperation(e.KeyChar.ToString());
        else if (e.KeyChar == '=')
            _engine.Equals();
        else if (e.KeyChar == '%')
            _engine.ApplyFunction("%");
        else if (e.KeyChar is 'p' or 'P')
            _engine.ApplyFunction("π");
        else if (e.KeyChar is 'e' or 'E')
            _engine.ApplyFunction("e");
        else if (e.KeyChar == '!')
            _engine.ApplyFunction("n!");
        else
            return;

        e.Handled = true;
        UpdateDisplay();
    }

    private void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
            _engine.Clear();
        else if (e.KeyCode == Keys.Delete)
            _engine.ClearEntry();
        else if (e.KeyCode == Keys.Back)
            _engine.Backspace();
        else
            return;

        e.Handled = true;
        e.SuppressKeyPress = true;
        UpdateDisplay();
    }

    private void InitializeCalculator()
    {
        Panel displayPanel = new Panel
        {
            Location = new Point(20, 15),
            Size = new Size(457, 92),
            BackColor = Color.FromArgb(20, 20, 20),
            BorderStyle = BorderStyle.None
        };
        this.Controls.Add(displayPanel);

        _modeLabel = new Label
        {
            Location = new Point(10, 8),
            Size = new Size(60, 22),
            Text = "DEG",
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.FromArgb(20, 20, 20),
            ForeColor = Color.FromArgb(0, 200, 100)
        };
        displayPanel.Controls.Add(_modeLabel);

        _expressionLabel = new Label
        {
            Location = new Point(75, 8),
            Size = new Size(372, 22),
            Text = "",
            Font = new Font("Segoe UI", 10, FontStyle.Regular),
            TextAlign = ContentAlignment.MiddleRight,
            BackColor = Color.FromArgb(20, 20, 20),
            ForeColor = Color.FromArgb(150, 150, 150)
        };
        displayPanel.Controls.Add(_expressionLabel);

        _display = new TextBox
        {
            Location = new Point(10, 38),
            Size = new Size(437, 45),
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            TextAlign = HorizontalAlignment.Right,
            ReadOnly = true,
            TabStop = false,
            Text = "0",
            BackColor = Color.FromArgb(20, 20, 20),
            ForeColor = Color.White,
            BorderStyle = BorderStyle.None
        };
        displayPanel.Controls.Add(_display);

        const int buttonWidth = 85;
        const int buttonHeight = 55;
        const int spacing = 8;
        const int startX = 20;
        const int startY = 122;

        string[][] rows =
        [
            ["sin", "cos", "tan", "log", "ln"],
            ["√", "x²", "xʸ", "1/x", "π"],
            ["RAD", "DEG", "n!", "⌫", "e"],
            ["7", "8", "9", "/", "C"],
            ["4", "5", "6", "*", "CE"],
            ["1", "2", "3", "-", "%"],
            ["0", ".", "=", "+", "+/-"]
        ];

        for (int r = 0; r < rows.Length; r++)
        {
            for (int c = 0; c < rows[r].Length; c++)
            {
                string label = rows[r][c];
                Button btn = CreateButton(
                    label,
                    startX + c * (buttonWidth + spacing),
                    startY + r * (buttonHeight + spacing),
                    buttonWidth,
                    buttonHeight,
                    OnButtonClick);

                if (label == "RAD") _radButton = btn;
                if (label == "DEG") _degButton = btn;
            }
        }

        UpdateModeButtons();
        UpdateDisplay();
    }

    private void OnButtonClick(object? sender, EventArgs e)
    {
        if (sender is not Button btn) return;
        string text = btn.Text;

        if (text.Length == 1 && char.IsDigit(text[0]))
            _engine.InputDigit(text);
        else if (text == ".")
            _engine.InputDecimal();
        else if (text is "+" or "-" or "*" or "/")
            _engine.SetOperation(text);
        else if (text == "=")
            _engine.Equals();
        else if (text == "C")
            _engine.Clear();
        else if (text == "CE")
            _engine.ClearEntry();
        else if (text == "⌫")
            _engine.Backspace();
        else if (text == "+/-")
            _engine.Negate();
        else
            _engine.ApplyFunction(text);

        UpdateModeButtons();
        UpdateDisplay();
    }

    private Button CreateButton(string text, int x, int y, int width, int height, EventHandler clickHandler)
    {
        Button btn = new Button
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, height),
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            TabStop = false,
            Cursor = Cursors.Hand
        };

        if (text is "C" or "CE" or "⌫")
        {
            btn.BackColor = Color.FromArgb(180, 50, 50);
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderColor = Color.FromArgb(200, 70, 70);
        }
        else if (text == "=")
        {
            btn.BackColor = Color.FromArgb(0, 120, 215);
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderColor = Color.FromArgb(0, 140, 235);
        }
        else if (text is "+" or "-" or "*" or "/")
        {
            btn.BackColor = Color.FromArgb(255, 140, 0);
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderColor = Color.FromArgb(255, 160, 30);
        }
        else if (text is "RAD" or "DEG")
        {
            btn.BackColor = Color.FromArgb(0, 150, 180);
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderColor = Color.FromArgb(0, 170, 200);
        }
        else if (char.IsDigit(text[0]) || text == ".")
        {
            btn.BackColor = Color.FromArgb(60, 60, 60);
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderColor = Color.FromArgb(80, 80, 80);
        }
        else
        {
            btn.BackColor = Color.FromArgb(50, 50, 50);
            btn.ForeColor = Color.FromArgb(220, 220, 220);
            btn.FlatAppearance.BorderColor = Color.FromArgb(70, 70, 70);
        }

        btn.FlatAppearance.BorderSize = 1;
        btn.FlatAppearance.MouseOverBackColor = AdjustBrightness(btn.BackColor, 1.2f);
        btn.FlatAppearance.MouseDownBackColor = AdjustBrightness(btn.BackColor, 0.8f);
        btn.Click += clickHandler;
        this.Controls.Add(btn);
        return btn;
    }

    private static Color AdjustBrightness(Color color, float factor) =>
        Color.FromArgb(
            Math.Min(255, (int)(color.R * factor)),
            Math.Min(255, (int)(color.G * factor)),
            Math.Min(255, (int)(color.B * factor)));

    private void UpdateDisplay()
    {
        _display.Text = _engine.CurrentInput;
        _display.ForeColor = _engine.HasError ? Color.FromArgb(255, 110, 110) : Color.White;
        _display.Font = _engine.CurrentInput.Length > 18
            ? new Font("Segoe UI", 14, FontStyle.Bold)
            : new Font("Segoe UI", 22, FontStyle.Bold);
        _expressionLabel.Text = _engine.DisplayExpression;
        _modeLabel.Text = _engine.IsRadianMode ? "RAD" : "DEG";
    }

    private void UpdateModeButtons()
    {
        ApplyModeStyle(_radButton, _engine.IsRadianMode);
        ApplyModeStyle(_degButton, !_engine.IsRadianMode);
    }

    private static void ApplyModeStyle(Button btn, bool active)
    {
        btn.BackColor = active ? Color.FromArgb(0, 200, 100) : Color.FromArgb(0, 150, 180);
        btn.FlatAppearance.BorderColor = active ? Color.FromArgb(0, 220, 120) : Color.FromArgb(0, 170, 200);
        btn.FlatAppearance.MouseOverBackColor = AdjustBrightness(btn.BackColor, 1.2f);
        btn.FlatAppearance.MouseDownBackColor = AdjustBrightness(btn.BackColor, 0.8f);
    }
}
