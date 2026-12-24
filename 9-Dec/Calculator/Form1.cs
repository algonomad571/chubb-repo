namespace Calculator;

public partial class Form1 : Form
{
    private readonly CalculatorEngine calculator = new();
    private readonly Label expressionLabel = new();
    private readonly Label resultLabel = new();
    private readonly Dictionary<string, Button> operatorButtons = new();
    private readonly Color operatorColor = Color.FromArgb(238, 235, 248);
    private readonly Color accentColor = Color.FromArgb(112, 95, 224);

    public Form1()
    {
        InitializeComponent();
        Text = "Calculator";
        ClientSize = new Size(380, 510);
        MinimumSize = new Size(340, 480);
        BackColor = Color.FromArgb(245, 243, 239);
        Font = new Font("Segoe UI", 11F);
        KeyPreview = true;
        KeyPress += HandleKeyPress;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 1,
            RowCount = 3,
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(layout);

        layout.Controls.Add(new Label
        {
            Text = "Calculator",
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        }, 0, 0);

        var display = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1 };
        display.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
        display.RowStyles.Add(new RowStyle(SizeType.Percent, 65));
        expressionLabel.Dock = DockStyle.Fill;
        expressionLabel.TextAlign = ContentAlignment.MiddleRight;
        expressionLabel.ForeColor = Color.FromArgb(130, 126, 138);
        expressionLabel.AutoEllipsis = true;
        resultLabel.Dock = DockStyle.Fill;
        resultLabel.TextAlign = ContentAlignment.MiddleRight;
        resultLabel.Font = new Font("Segoe UI", 30F);
        resultLabel.AutoEllipsis = true;
        display.Controls.Add(expressionLabel, 0, 0);
        display.Controls.Add(resultLabel, 0, 1);
        layout.Controls.Add(display, 0, 1);

        var keys = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 5 };
        for (int i = 0; i < 4; i++)
            keys.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        for (int i = 0; i < 5; i++)
            keys.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
        layout.Controls.Add(keys, 0, 2);

        AddButton(keys, "AC", 0, 0, () => calculator.Clear(), utility: true);
        AddButton(keys, "+/−", 1, 0, () => calculator.ChangeSign(), utility: true);
        AddButton(keys, "%", 2, 0, () => calculator.Percent(), utility: true);
        AddOperator(keys, "÷", "/", 3, 0);
        AddDigit(keys, "7", 0, 1);
        AddDigit(keys, "8", 1, 1);
        AddDigit(keys, "9", 2, 1);
        AddOperator(keys, "×", "*", 3, 1);
        AddDigit(keys, "4", 0, 2);
        AddDigit(keys, "5", 1, 2);
        AddDigit(keys, "6", 2, 2);
        AddOperator(keys, "−", "-", 3, 2);
        AddDigit(keys, "1", 0, 3);
        AddDigit(keys, "2", 1, 3);
        AddDigit(keys, "3", 2, 3);
        AddOperator(keys, "+", "+", 3, 3);
        Button zero = AddButton(keys, "0", 0, 4, () => calculator.InputDigit('0'));
        keys.SetColumnSpan(zero, 2);
        AddButton(keys, ".", 2, 4, () => calculator.InputDecimal());
        AddButton(keys, "=", 3, 4, () => calculator.Equals(), equals: true);
        RefreshDisplay();
    }

    private Button AddButton(TableLayoutPanel keys, string text, int column, int row,
        Action action, bool utility = false, bool equals = false, bool isOperator = false)
    {
        var button = new Button
        {
            Text = text,
            Dock = DockStyle.Fill,
            Margin = new Padding(4),
            FlatStyle = FlatStyle.Flat,
            BackColor = equals ? accentColor : isOperator ? operatorColor :
                utility ? Color.FromArgb(232, 229, 244) : Color.FromArgb(241, 240, 243),
            ForeColor = equals ? Color.White : utility || isOperator ?
                Color.FromArgb(91, 76, 179) : Color.FromArgb(52, 50, 58),
            Font = new Font("Segoe UI", 16F),
            UseVisualStyleBackColor = false,
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => { action(); RefreshDisplay(); };
        keys.Controls.Add(button, column, row);
        return button;
    }

    private void AddDigit(TableLayoutPanel keys, string digit, int column, int row) =>
        AddButton(keys, digit, column, row, () => calculator.InputDigit(digit[0]));

    private void AddOperator(TableLayoutPanel keys, string text, string operation, int column, int row) =>
        operatorButtons.Add(operation, AddButton(keys, text, column, row,
            () => calculator.ChooseOperator(operation), isOperator: true));

    private void RefreshDisplay()
    {
        resultLabel.Text = calculator.Display;
        expressionLabel.Text = calculator.Expression;
        foreach (var (operation, button) in operatorButtons)
        {
            bool selected = calculator.Operator == operation;
            button.BackColor = selected ? accentColor : operatorColor;
            button.ForeColor = selected ? Color.White : Color.FromArgb(91, 76, 179);
        }
    }

    private void HandleKeyPress(object? sender, KeyPressEventArgs e)
    {
        if (e.KeyChar is >= '0' and <= '9')
            calculator.InputDigit(e.KeyChar);
        else
        {
            switch (e.KeyChar)
            {
                case '.': calculator.InputDecimal(); break;
                case '+': case '-': case '*': case '/':
                    calculator.ChooseOperator(e.KeyChar.ToString()); break;
                case '=': calculator.Equals(); break;
                case '%': calculator.Percent(); break;
                default: return;
            }
        }
        e.Handled = true;
        RefreshDisplay();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Enter: calculator.Equals(); break;
            case Keys.Back: calculator.Backspace(); break;
            case Keys.Escape: calculator.Clear(); break;
            default: return base.ProcessCmdKey(ref msg, keyData);
        }
        RefreshDisplay();
        return true;
    }
}
