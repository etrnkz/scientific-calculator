using System.Globalization;

namespace ScientificCalculator;

public sealed class CalculatorEngine
{
    public const int MaxInputLength = 32;
    private const double ZeroSnapEpsilon = 1e-12;

    private string _currentInput = "0";
    private string _operation = "";
    private string _lastOperation = "";
    private double _firstOperand;
    private double _lastSecondOperand;
    private bool _isNewInput = true;
    private bool _isRadianMode;
    private bool _hasError;
    private string _displayExpression = "";

    public string CurrentInput => _currentInput;
    public string DisplayExpression => _displayExpression;
    public bool IsRadianMode => _isRadianMode;
    public bool HasError => _hasError;

    public void SetRadianMode(bool radian) => _isRadianMode = radian;

    public void InputDigit(string digit)
    {
        if (string.IsNullOrEmpty(digit) || digit.Length != 1 || !char.IsDigit(digit[0]))
            return;

        if (_hasError)
            Clear();

        if (_isNewInput)
        {
            _currentInput = digit;
            _isNewInput = false;
            return;
        }

        if (_currentInput.Length >= MaxInputLength)
            return;

        _currentInput = _currentInput == "0" ? digit : _currentInput + digit;
    }

    public void InputDecimal()
    {
        if (_hasError)
            Clear();

        if (_isNewInput)
        {
            _currentInput = "0.";
            _isNewInput = false;
            return;
        }

        if (_currentInput.Length >= MaxInputLength || _currentInput.Contains('.'))
            return;

        _currentInput += ".";
    }

    public void Backspace()
    {
        if (_hasError)
        {
            Clear();
            return;
        }

        if (_isNewInput)
            return;

        if (_currentInput.Length <= 1 || (_currentInput.Length == 2 && _currentInput[0] == '-'))
        {
            _currentInput = "0";
            _isNewInput = true;
        }
        else
        {
            _currentInput = _currentInput[..^1];
        }
    }

    public void Clear()
    {
        _currentInput = "0";
        _operation = "";
        _lastOperation = "";
        _firstOperand = 0;
        _lastSecondOperand = 0;
        _isNewInput = true;
        _hasError = false;
        _displayExpression = "";
    }

    public void ClearEntry()
    {
        if (_hasError)
        {
            Clear();
            return;
        }

        _currentInput = "0";
        _isNewInput = true;
    }

    public void Negate()
    {
        if (_hasError)
            return;

        if (!TryParseCurrent(out double value))
        {
            SetError("Invalid input");
            return;
        }

        _currentInput = FormatNumber(value == 0 ? 0 : -value);
    }

    public void SetOperation(string op)
    {
        if (op is not ("+" or "-" or "*" or "/" or "^"))
            return;

        if (_hasError)
            return;

        if (_operation != "" && !_isNewInput)
        {
            CalculatePending();
            if (_hasError)
                return;
        }

        if (!TryParseCurrent(out double value))
        {
            SetError("Invalid input");
            return;
        }

        _firstOperand = value;
        _operation = op;
        _lastOperation = "";
        _displayExpression = $"{FormatNumber(_firstOperand)} {op}";
        _isNewInput = true;
    }

    public void Equals()
    {
        if (_hasError)
            return;

        if (_operation != "")
        {
            if (!TryParseCurrent(out double secondOperand))
            {
                SetError("Invalid input");
                return;
            }

            _lastOperation = _operation;
            _lastSecondOperand = secondOperand;
            double first = _firstOperand;
            if (!ApplyBinaryOperation(first, secondOperand, _operation, out double result, out string error))
            {
                SetError(error);
                return;
            }

            _displayExpression = $"{FormatNumber(first)} {_operation} {FormatNumber(secondOperand)} =";
            _operation = "";
            _firstOperand = result;
            _currentInput = FormatNumber(result);
            _isNewInput = true;
        }
        else if (_lastOperation != "")
        {
            if (!TryParseCurrent(out double current))
            {
                SetError("Invalid input");
                return;
            }

            if (!ApplyBinaryOperation(current, _lastSecondOperand, _lastOperation, out double result, out string error))
            {
                SetError(error);
                return;
            }

            _displayExpression = $"{FormatNumber(current)} {_lastOperation} {FormatNumber(_lastSecondOperand)} =";
            _firstOperand = result;
            _currentInput = FormatNumber(result);
            _isNewInput = true;
        }
    }

    public void ApplyFunction(string func)
    {
        switch (func)
        {
            case "RAD":
                _isRadianMode = true;
                return;
            case "DEG":
                _isRadianMode = false;
                return;
            case "xʸ":
            case "^":
                SetOperation("^");
                return;
            case "π":
                if (_hasError) Clear();
                _currentInput = FormatNumber(Math.PI);
                _isNewInput = true;
                return;
            case "e":
                if (_hasError) Clear();
                _currentInput = FormatNumber(Math.E);
                _isNewInput = true;
                return;
        }

        if (_hasError)
            return;

        if (!TryParseCurrent(out double value))
        {
            SetError("Invalid input");
            return;
        }

        double result;
        switch (func)
        {
            case "sin":
                result = SnapZero(Math.Sin(ToRadians(value)));
                break;
            case "cos":
                result = SnapZero(Math.Cos(ToRadians(value)));
                break;
            case "tan":
                if (!_isRadianMode && IsOddMultipleOf90(value))
                {
                    SetError("Undefined");
                    return;
                }
                double tanVal = Math.Tan(ToRadians(value));
                if (!double.IsFinite(tanVal) || Math.Abs(tanVal) > 1e15)
                {
                    SetError("Undefined");
                    return;
                }
                result = SnapZero(tanVal);
                break;
            case "log":
                if (value <= 0)
                {
                    SetError("Invalid input");
                    return;
                }
                result = Math.Log10(value);
                break;
            case "ln":
                if (value <= 0)
                {
                    SetError("Invalid input");
                    return;
                }
                result = Math.Log(value);
                break;
            case "√":
                if (value < 0)
                {
                    SetError("Invalid input");
                    return;
                }
                result = Math.Sqrt(value);
                break;
            case "x²":
                result = value * value;
                break;
            case "1/x":
                if (value == 0)
                {
                    SetError("Cannot divide by zero");
                    return;
                }
                result = 1.0 / value;
                break;
            case "%":
                result = value / 100.0;
                break;
            case "n!":
                if (value < 0 || value > 170 || Math.Abs(value - Math.Truncate(value)) > 0)
                {
                    SetError("Invalid input");
                    return;
                }
                result = Factorial((int)value);
                break;
            default:
                return;
        }

        if (!double.IsFinite(result))
        {
            SetError("Overflow");
            return;
        }

        _currentInput = FormatNumber(result);
        _isNewInput = true;
    }

    private void CalculatePending()
    {
        if (!TryParseCurrent(out double secondOperand))
        {
            SetError("Invalid input");
            return;
        }

        if (!ApplyBinaryOperation(_firstOperand, secondOperand, _operation, out double result, out string error))
        {
            SetError(error);
            return;
        }

        _firstOperand = result;
        _currentInput = FormatNumber(result);
        _isNewInput = true;
    }

    private static bool ApplyBinaryOperation(double a, double b, string op, out double result, out string error)
    {
        error = "";
        result = 0;

        switch (op)
        {
            case "+":
                result = a + b;
                break;
            case "-":
                result = a - b;
                break;
            case "*":
                result = a * b;
                break;
            case "/":
                if (b == 0)
                {
                    error = "Cannot divide by zero";
                    return false;
                }
                result = a / b;
                break;
            case "^":
                if (a == 0 && b < 0)
                {
                    error = "Cannot divide by zero";
                    return false;
                }
                if (a < 0 && Math.Abs(b - Math.Truncate(b)) > 0)
                {
                    error = "Invalid input";
                    return false;
                }
                result = Math.Pow(a, b);
                break;
            default:
                error = "Invalid operation";
                return false;
        }

        if (!double.IsFinite(result))
        {
            error = "Overflow";
            return false;
        }

        if (result == 0)
            result = 0;

        return true;
    }

    private double ToRadians(double value) => _isRadianMode ? value : value * Math.PI / 180.0;

    private static bool IsOddMultipleOf90(double degrees)
    {
        double normalized = ((degrees % 180.0) + 180.0) % 180.0;
        return Math.Abs(normalized - 90.0) < 1e-10;
    }

    private static double Factorial(int n)
    {
        double acc = 1.0;
        for (int i = 2; i <= n; i++)
            acc *= i;
        return acc;
    }

    private static double SnapZero(double value) => Math.Abs(value) < ZeroSnapEpsilon ? 0.0 : value;

    private bool TryParseCurrent(out double value) =>
        double.TryParse(_currentInput, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
        && double.IsFinite(value);

    private static string FormatNumber(double value)
    {
        if (value == 0)
            return "0";
        return value.ToString("G15", CultureInfo.InvariantCulture);
    }

    private void SetError(string message)
    {
        _currentInput = message;
        _operation = "";
        _lastOperation = "";
        _displayExpression = "";
        _hasError = true;
        _isNewInput = true;
    }
}
