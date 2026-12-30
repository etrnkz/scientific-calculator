namespace ScientificCalculator;

public partial class Form1 : Form
{
    private string currentInput = "0";
    private string operation = "";
    private double firstOperand = 0;
    private bool isNewInput = true;
    private bool isRadianMode = false; // Start in DEG mode by default
    private string displayExpression = ""; // To show the full expression

    public Form1()
    {
        InitializeComponent();
        this.Text = "Scientific Calculator";
        this.Size = new Size(520, 650);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.BackColor = Color.FromArgb(32, 32, 32);
        this.KeyPreview = true;
        this.KeyPress += Form1_KeyPress;
        this.KeyDown += Form1_KeyDown;
        InitializeCalculator();
    }

    private void Form1_KeyPress(object? sender, KeyPressEventArgs e)
    {
        // Handle number and operator keys
        if (char.IsDigit(e.KeyChar))
        {
            SimulateButtonClick(e.KeyChar.ToString());
        }
        else if (e.KeyChar == '.')
        {
            Decimal_Click(null, EventArgs.Empty);
        }
        else if (e.KeyChar == '+' || e.KeyChar == '-' || e.KeyChar == '*' || e.KeyChar == '/')
        {
            SimulateOperationClick(e.KeyChar.ToString());
        }
        else if (e.KeyChar == '=' || e.KeyChar == '\r') // Enter key
        {
            Equals_Click(null, EventArgs.Empty);
        }
        else if (e.KeyChar == '%')
        {
            SimulateScientificClick("%");
        }
    }

    private void Form1_KeyDown(object? sender, KeyEventArgs e)
    {
        // Handle special keys
        if (e.KeyCode == Keys.Escape)
        {
            Clear_Click(null, EventArgs.Empty);
        }
        else if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete)
        {
            ClearEntry_Click(null, EventArgs.Empty);
        }
    }

    private void SimulateButtonClick(string text)
    {
        if (isNewInput)
        {
            currentInput = text;
            isNewInput = false;
        }
        else
        {
            if (currentInput == "0")
                currentInput = text;
            else
                currentInput += text;
        }
        UpdateDisplay();
    }

    private void SimulateOperationClick(string op)
    {
        if (operation != "" && !isNewInput)
        {
            CalculateResult();
        }

        firstOperand = double.Parse(currentInput);
        operation = op;
        displayExpression = $"{firstOperand} {operation}";
        isNewInput = true;
        UpdateDisplay();
    }

    private void SimulateScientificClick(string func)
    {
        double value = double.Parse(currentInput);
        double result = 0;

        if (func == "%")
        {
            result = value / 100;
            currentInput = result.ToString();
            isNewInput = true;
            UpdateDisplay();
        }
    }

    private void InitializeCalculator()
    {
        // Display panel background
        Panel displayPanel = new Panel
        {
            Location = new Point(15, 15),
            Size = new Size(475, 90),
            BackColor = Color.FromArgb(20, 20, 20),
            BorderStyle = BorderStyle.None
        };
        this.Controls.Add(displayPanel);

        // Expression display (shows the operation)
        Label expressionLabel = new Label
        {
            Name = "expressionLabel",
            Location = new Point(10, 8),
            Size = new Size(455, 25),
            Text = "",
            Font = new Font("Segoe UI", 10, FontStyle.Regular),
            TextAlign = ContentAlignment.MiddleRight,
            BackColor = Color.FromArgb(20, 20, 20),
            ForeColor = Color.FromArgb(150, 150, 150)
        };
        displayPanel.Controls.Add(expressionLabel);

        // Display
        TextBox display = new TextBox
        {
            Name = "display",
            Location = new Point(10, 40),
            Size = new Size(455, 45),
            Font = new Font("Segoe UI", 24, FontStyle.Bold),
            TextAlign = HorizontalAlignment.Right,
            ReadOnly = true,
            Text = "0",
            BackColor = Color.FromArgb(20, 20, 20),
            ForeColor = Color.FromArgb(255, 255, 255),
            BorderStyle = BorderStyle.None
        };
        displayPanel.Controls.Add(display);

        // Mode indicator (moved to bottom left of display panel)
        Label modeLabel = new Label
        {
            Name = "modeLabel",
            Location = new Point(10, 8),
            Size = new Size(60, 25),
            Text = "DEG", // Start with DEG mode
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            BackColor = Color.FromArgb(20, 20, 20),
            ForeColor = Color.FromArgb(0, 200, 255)
        };
        displayPanel.Controls.Add(modeLabel);

        int buttonWidth = 85;
        int buttonHeight = 55;
        int spacing = 8;
        int startX = 20;
        int startY = 120;

        // Scientific function buttons (Row 1)
        string[] scientificRow1 = { "sin", "cos", "tan", "log", "ln" };
        for (int i = 0; i < scientificRow1.Length; i++)
        {
            CreateButton(scientificRow1[i], startX + i * (buttonWidth + spacing), startY, buttonWidth, buttonHeight, ScientificFunction_Click);
        }

        // Scientific function buttons (Row 2)
        string[] scientificRow2 = { "√", "x²", "xʸ", "1/x", "π" };
        for (int i = 0; i < scientificRow2.Length; i++)
        {
            CreateButton(scientificRow2[i], startX + i * (buttonWidth + spacing), startY + buttonHeight + spacing, buttonWidth, buttonHeight, ScientificFunction_Click);
        }

        // Scientific function buttons (Row 3)
        string[] scientificRow3 = { "RAD", "DEG", "(", ")", "e" };
        for (int i = 0; i < scientificRow3.Length; i++)
        {
            CreateButton(scientificRow3[i], startX + i * (buttonWidth + spacing), startY + 2 * (buttonHeight + spacing), buttonWidth, buttonHeight, ScientificFunction_Click);
        }

        // Number and operation buttons
        int numStartY = startY + 3 * (buttonHeight + spacing);

        // Row 1: 7, 8, 9, /, C
        CreateButton("7", startX, numStartY, buttonWidth, buttonHeight, Number_Click);
        CreateButton("8", startX + (buttonWidth + spacing), numStartY, buttonWidth, buttonHeight, Number_Click);
        CreateButton("9", startX + 2 * (buttonWidth + spacing), numStartY, buttonWidth, buttonHeight, Number_Click);
        CreateButton("/", startX + 3 * (buttonWidth + spacing), numStartY, buttonWidth, buttonHeight, Operation_Click);
        CreateButton("C", startX + 4 * (buttonWidth + spacing), numStartY, buttonWidth, buttonHeight, Clear_Click);

        // Row 2: 4, 5, 6, *, CE
        CreateButton("4", startX, numStartY + (buttonHeight + spacing), buttonWidth, buttonHeight, Number_Click);
        CreateButton("5", startX + (buttonWidth + spacing), numStartY + (buttonHeight + spacing), buttonWidth, buttonHeight, Number_Click);
        CreateButton("6", startX + 2 * (buttonWidth + spacing), numStartY + (buttonHeight + spacing), buttonWidth, buttonHeight, Number_Click);
        CreateButton("*", startX + 3 * (buttonWidth + spacing), numStartY + (buttonHeight + spacing), buttonWidth, buttonHeight, Operation_Click);
        CreateButton("CE", startX + 4 * (buttonWidth + spacing), numStartY + (buttonHeight + spacing), buttonWidth, buttonHeight, ClearEntry_Click);

        // Row 3: 1, 2, 3, -, %
        CreateButton("1", startX, numStartY + 2 * (buttonHeight + spacing), buttonWidth, buttonHeight, Number_Click);
        CreateButton("2", startX + (buttonWidth + spacing), numStartY + 2 * (buttonHeight + spacing), buttonWidth, buttonHeight, Number_Click);
        CreateButton("3", startX + 2 * (buttonWidth + spacing), numStartY + 2 * (buttonHeight + spacing), buttonWidth, buttonHeight, Number_Click);
        CreateButton("-", startX + 3 * (buttonWidth + spacing), numStartY + 2 * (buttonHeight + spacing), buttonWidth, buttonHeight, Operation_Click);
        CreateButton("%", startX + 4 * (buttonWidth + spacing), numStartY + 2 * (buttonHeight + spacing), buttonWidth, buttonHeight, ScientificFunction_Click);

        // Row 4: 0, ., =, +, +/-
        CreateButton("0", startX, numStartY + 3 * (buttonHeight + spacing), buttonWidth, buttonHeight, Number_Click);
        CreateButton(".", startX + (buttonWidth + spacing), numStartY + 3 * (buttonHeight + spacing), buttonWidth, buttonHeight, Decimal_Click);
        CreateButton("=", startX + 2 * (buttonWidth + spacing), numStartY + 3 * (buttonHeight + spacing), buttonWidth, buttonHeight, Equals_Click);
        CreateButton("+", startX + 3 * (buttonWidth + spacing), numStartY + 3 * (buttonHeight + spacing), buttonWidth, buttonHeight, Operation_Click);
        CreateButton("+/-", startX + 4 * (buttonWidth + spacing), numStartY + 3 * (buttonHeight + spacing), buttonWidth, buttonHeight, Negate_Click);

        // Initialize mode button states
        UpdateModeButtons();
    }

    private void CreateButton(string text, int x, int y, int width, int height, EventHandler clickHandler)
    {
        Button btn = new Button
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, height),
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };

        // Color scheme based on button type
        if (text == "C" || text == "CE")
        {
            // Clear buttons - Red accent
            btn.BackColor = Color.FromArgb(180, 50, 50);
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderColor = Color.FromArgb(200, 70, 70);
        }
        else if (text == "=" )
        {
            // Equals button - Blue accent
            btn.BackColor = Color.FromArgb(0, 120, 215);
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderColor = Color.FromArgb(0, 140, 235);
        }
        else if ("+-*/".Contains(text))
        {
            // Operation buttons - Orange accent
            btn.BackColor = Color.FromArgb(255, 140, 0);
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderColor = Color.FromArgb(255, 160, 30);
        }
        else if (text == "RAD" || text == "DEG")
        {
            // Mode buttons - Cyan accent
            btn.BackColor = Color.FromArgb(0, 150, 180);
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderColor = Color.FromArgb(0, 170, 200);
        }
        else if (char.IsDigit(text[0]) || text == "." || text == "0")
        {
            // Number buttons - Dark gray
            btn.BackColor = Color.FromArgb(60, 60, 60);
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderColor = Color.FromArgb(80, 80, 80);
        }
        else
        {
            // Scientific function buttons - Medium gray
            btn.BackColor = Color.FromArgb(50, 50, 50);
            btn.ForeColor = Color.FromArgb(220, 220, 220);
            btn.FlatAppearance.BorderColor = Color.FromArgb(70, 70, 70);
        }

        btn.FlatAppearance.BorderSize = 1;
        btn.FlatAppearance.MouseOverBackColor = AdjustBrightness(btn.BackColor, 1.2f);
        btn.FlatAppearance.MouseDownBackColor = AdjustBrightness(btn.BackColor, 0.8f);

        btn.Click += clickHandler;
        this.Controls.Add(btn);
    }

    private Color AdjustBrightness(Color color, float factor)
    {
        int r = Math.Min(255, (int)(color.R * factor));
        int g = Math.Min(255, (int)(color.G * factor));
        int b = Math.Min(255, (int)(color.B * factor));
        return Color.FromArgb(r, g, b);
    }

    private void Number_Click(object? sender, EventArgs e)
    {
        Button? btn = sender as Button;
        if (btn == null) return;

        if (isNewInput)
        {
            currentInput = btn.Text;
            isNewInput = false;
        }
        else
        {
            if (currentInput == "0")
                currentInput = btn.Text;
            else
                currentInput += btn.Text;
        }
        UpdateDisplay();
    }

    private void Decimal_Click(object? sender, EventArgs e)
    {
        if (isNewInput)
        {
            currentInput = "0.";
            isNewInput = false;
        }
        else if (!currentInput.Contains("."))
        {
            currentInput += ".";
        }
        UpdateDisplay();
    }

    private void Operation_Click(object? sender, EventArgs e)
    {
        Button? btn = sender as Button;
        if (btn == null) return;

        if (operation != "" && !isNewInput)
        {
            CalculateResult();
        }

        firstOperand = double.Parse(currentInput);
        operation = btn.Text;
        displayExpression = $"{firstOperand} {operation}";
        isNewInput = true;
        UpdateDisplay();
    }

    private void Equals_Click(object? sender, EventArgs e)
    {
        CalculateResult();
        operation = "";
        displayExpression = "";
        UpdateDisplay();
    }

    private void CalculateResult()
    {
        if (operation == "") return;

        double secondOperand = double.Parse(currentInput);
        double result = 0;

        switch (operation)
        {
            case "+":
                result = firstOperand + secondOperand;
                break;
            case "-":
                result = firstOperand - secondOperand;
                break;
            case "*":
                result = firstOperand * secondOperand;
                break;
            case "/":
                if (secondOperand != 0)
                    result = firstOperand / secondOperand;
                else
                {
                    MessageBox.Show("Cannot divide by zero!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Clear_Click(null, EventArgs.Empty);
                    return;
                }
                break;
        }

        currentInput = result.ToString();
        firstOperand = result;
        isNewInput = true;
        UpdateDisplay();
    }

    private void ScientificFunction_Click(object? sender, EventArgs e)
    {
        Button? btn = sender as Button;
        if (btn == null) return;

        double value = double.Parse(currentInput);
        double result = 0;

        switch (btn.Text)
        {
            case "sin":
                result = isRadianMode ? Math.Sin(value) : Math.Sin(value * Math.PI / 180);
                break;
            case "cos":
                result = isRadianMode ? Math.Cos(value) : Math.Cos(value * Math.PI / 180);
                break;
            case "tan":
                result = isRadianMode ? Math.Tan(value) : Math.Tan(value * Math.PI / 180);
                break;
            case "log":
                result = Math.Log10(value);
                break;
            case "ln":
                result = Math.Log(value);
                break;
            case "√":
                result = Math.Sqrt(value);
                break;
            case "x²":
                result = Math.Pow(value, 2);
                break;
            case "xʸ":
                firstOperand = value;
                operation = "^";
                isNewInput = true;
                return;
            case "1/x":
                if (value != 0)
                    result = 1 / value;
                else
                {
                    MessageBox.Show("Cannot divide by zero!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                break;
            case "π":
                result = Math.PI;
                break;
            case "e":
                result = Math.E;
                break;
            case "%":
                result = value / 100;
                break;
            case "RAD":
                isRadianMode = true;
                UpdateModeLabel();
                UpdateModeButtons();
                return;
            case "DEG":
                isRadianMode = false;
                UpdateModeLabel();
                UpdateModeButtons();
                return;
            case "(":
            case ")":
                // Parentheses would require expression parsing - simplified for this implementation
                return;
        }

        if (operation == "^")
        {
            result = Math.Pow(firstOperand, value);
            operation = "";
        }

        currentInput = result.ToString();
        isNewInput = true;
        UpdateDisplay();
    }

    private void Clear_Click(object? sender, EventArgs e)
    {
        currentInput = "0";
        operation = "";
        firstOperand = 0;
        isNewInput = true;
        displayExpression = "";
        UpdateDisplay();
    }

    private void ClearEntry_Click(object? sender, EventArgs e)
    {
        currentInput = "0";
        isNewInput = true;
        UpdateDisplay();
    }

    private void Negate_Click(object? sender, EventArgs e)
    {
        double value = double.Parse(currentInput);
        currentInput = (-value).ToString();
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        // Search in all controls including nested ones
        TextBox? display = FindControlRecursive(this, "display") as TextBox;
        if (display != null)
        {
            display.Text = currentInput;
        }

        // Update expression label
        Label? expressionLabel = FindControlRecursive(this, "expressionLabel") as Label;
        if (expressionLabel != null)
        {
            expressionLabel.Text = displayExpression;
        }
    }

    private void UpdateModeLabel()
    {
        // Search in all controls including nested ones
        Label? modeLabel = FindControlRecursive(this, "modeLabel") as Label;
        if (modeLabel != null)
        {
            modeLabel.Text = isRadianMode ? "RAD" : "DEG";
        }
    }

    private void UpdateModeButtons()
    {
        // Update the visual state of RAD/DEG buttons
        foreach (Control control in this.Controls)
        {
            if (control is Button btn)
            {
                if (btn.Text == "RAD")
                {
                    if (isRadianMode)
                    {
                        btn.BackColor = Color.FromArgb(0, 200, 100); // Active green
                        btn.FlatAppearance.BorderColor = Color.FromArgb(0, 220, 120);
                        btn.FlatAppearance.MouseOverBackColor = AdjustBrightness(btn.BackColor, 1.2f);
                        btn.FlatAppearance.MouseDownBackColor = AdjustBrightness(btn.BackColor, 0.8f);
                    }
                    else
                    {
                        btn.BackColor = Color.FromArgb(0, 150, 180); // Inactive cyan
                        btn.FlatAppearance.BorderColor = Color.FromArgb(0, 170, 200);
                        btn.FlatAppearance.MouseOverBackColor = AdjustBrightness(btn.BackColor, 1.2f);
                        btn.FlatAppearance.MouseDownBackColor = AdjustBrightness(btn.BackColor, 0.8f);
                    }
                }
                else if (btn.Text == "DEG")
                {
                    if (!isRadianMode)
                    {
                        btn.BackColor = Color.FromArgb(0, 200, 100); // Active green
                        btn.FlatAppearance.BorderColor = Color.FromArgb(0, 220, 120);
                        btn.FlatAppearance.MouseOverBackColor = AdjustBrightness(btn.BackColor, 1.2f);
                        btn.FlatAppearance.MouseDownBackColor = AdjustBrightness(btn.BackColor, 0.8f);
                    }
                    else
                    {
                        btn.BackColor = Color.FromArgb(0, 150, 180); // Inactive cyan
                        btn.FlatAppearance.BorderColor = Color.FromArgb(0, 170, 200);
                        btn.FlatAppearance.MouseOverBackColor = AdjustBrightness(btn.BackColor, 1.2f);
                        btn.FlatAppearance.MouseDownBackColor = AdjustBrightness(btn.BackColor, 0.8f);
                    }
                }
            }
        }
        // Force the form to refresh
        this.Refresh();
    }

    private Control? FindControlRecursive(Control parent, string name)
    {
        if (parent.Name == name)
            return parent;

        foreach (Control child in parent.Controls)
        {
            var result = FindControlRecursive(child, name);
            if (result != null)
                return result;
        }
        return null;
    }
}
