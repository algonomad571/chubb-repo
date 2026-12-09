using System.Globalization;

namespace Calculator;

internal sealed class CalculatorEngine
{
    private double? firstOperand;
    private bool waitingForOperand;
    private string? lastOperator;
    private double? lastOperand;

    public string Display { get; private set; } = "0";
    public string Expression { get; private set; } = "";
    public string? Operator { get; private set; }

    public void InputDigit(char digit)
    {
        if (digit is < '0' or > '9')
            throw new ArgumentOutOfRangeException(nameof(digit));

        if (Display == "Error")
            Clear();
        if (waitingForOperand || Display.Contains('E'))
        {
            Display = digit.ToString();
            waitingForOperand = false;
        }
        else if (Display.Length < 16)
            Display = Display == "0" ? digit.ToString() : Display + digit;

        if (Operator is null)
        {
            Expression = "";
            lastOperator = null;
            lastOperand = null;
        }
    }

    public void InputDecimal()
    {
        if (Display == "Error")
            Clear();
        if (waitingForOperand || Display.Contains('E'))
        {
            Display = "0.";
            waitingForOperand = false;
        }
        else if (!Display.Contains('.') && Display.Length < 16)
            Display += ".";
        if (Operator is null)
        {
            Expression = "";
            lastOperator = null;
            lastOperand = null;
        }
    }

    public void ChooseOperator(string operation)
    {
        if (operation is not ("+" or "-" or "*" or "/"))
            throw new ArgumentOutOfRangeException(nameof(operation));
        if (Display == "Error")
            return;

        double input = ParseDisplay();
        if (Operator is not null && !waitingForOperand)
        {
            if (!TryCalculate(firstOperand!.Value, input, Operator, out double result))
                return;
            Display = Format(result);
            firstOperand = ParseDisplay();
        }
        else
            firstOperand = input;

        Operator = operation;
        waitingForOperand = true;
        lastOperator = null;
        lastOperand = null;
        Expression = $"{Display} {Symbol(operation)}";
    }

    public void Equals()
    {
        if (Display == "Error")
            return;

        double left;
        double right;
        string operation;
        if (Operator is not null && !waitingForOperand)
        {
            left = firstOperand!.Value;
            right = ParseDisplay();
            operation = Operator;
        }
        else if (Operator is null && lastOperator is not null && lastOperand.HasValue)
        {
            left = ParseDisplay();
            right = lastOperand.Value;
            operation = lastOperator;
        }
        else
            return;

        if (!TryCalculate(left, right, operation, out double result))
            return;
        Expression = $"{Format(left)} {Symbol(operation)} {Format(right)} =";
        Display = Format(result);
        lastOperator = operation;
        lastOperand = right;
        Operator = null;
        waitingForOperand = true;
    }

    public void ChangeSign()
    {
        if (Display == "Error")
            return;
        if (Operator is not null && waitingForOperand)
        {
            Display = "0";
            waitingForOperand = false;
        }
        if (ParseDisplay() != 0)
            Display = Display.StartsWith('-') ? Display[1..] : "-" + Display;
    }

    public void Percent()
    {
        if (Display == "Error")
            return;
        if (Operator is not null && waitingForOperand)
        {
            Display = "0";
            waitingForOperand = false;
        }
        Display = Format(ParseDisplay() / 100);
    }

    public void Backspace()
    {
        if (waitingForOperand || Display == "Error")
            return;
        if (Display.Contains('E'))
        {
            Display = "0";
            return;
        }
        Display = Display.Length > 1 ? Display[..^1] : "0";
        if (Display == "-")
            Display = "0";
    }

    public void Clear()
    {
        Display = "0";
        Expression = "";
        firstOperand = null;
        Operator = null;
        waitingForOperand = false;
        lastOperator = null;
        lastOperand = null;
    }

    private bool TryCalculate(double left, double right, string operation, out double result)
    {
        if (operation == "/" && right == 0)
        {
            ShowError("Cannot divide by zero");
            result = 0;
            return false;
        }

        result = operation switch
        {
            "+" => left + right,
            "-" => left - right,
            "*" => left * right,
            "/" => left / right,
            _ => throw new ArgumentOutOfRangeException(nameof(operation)),
        };
        if (!double.IsFinite(result))
        {
            ShowError("Result is too large");
            return false;
        }
        return true;
    }

    private void ShowError(string message)
    {
        Clear();
        Display = "Error";
        Expression = message;
        waitingForOperand = true;
    }

    private double ParseDisplay() => double.Parse(Display, CultureInfo.InvariantCulture);

    private static string Format(double value) => value.ToString("G12", CultureInfo.InvariantCulture);

    private static string Symbol(string operation) => operation switch
    {
        "/" => "÷",
        "*" => "×",
        "-" => "−",
        _ => operation,
    };
}
