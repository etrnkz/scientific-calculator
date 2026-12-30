using System.Globalization;
using ScientificCalculator;

int passed = 0;

void AssertEqual<T>(T expected, T actual, string name)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
        throw new Exception($"FAIL [{name}]: expected '{expected}', got '{actual}'");
    passed++;
}

void AssertTrue(bool cond, string name)
{
    if (!cond)
        throw new Exception($"FAIL [{name}]");
    passed++;
}

void Type(CalculatorEngine e, string s)
{
    foreach (char ch in s)
    {
        if (char.IsDigit(ch)) e.InputDigit(ch.ToString());
        else if (ch == '.') e.InputDecimal();
        else if (ch is '+' or '-' or '*' or '/' or '^') e.SetOperation(ch.ToString());
        else if (ch == '=') e.Equals();
    }
}

// 1. Basic arithmetic + repeated '=' chaining
var calc = new CalculatorEngine();
Type(calc, "2+3=");
AssertEqual("5", calc.CurrentInput, "2+3=");
calc.Equals();
AssertEqual("8", calc.CurrentInput, "repeat = 1");
calc.Equals();
AssertEqual("11", calc.CurrentInput, "repeat = 2");

// 2. Power operator (xʸ) with '=' and chained with trig
calc.Clear();
Type(calc, "2^3=");
AssertEqual("8", calc.CurrentInput, "2^3=");
calc.Clear();
Type(calc, "2^3");
calc.ApplyFunction("sin");
AssertTrue(!calc.HasError && calc.CurrentInput.StartsWith("0.052335956"), "2^3 then sin(3°) does not overwrite with 8");

// 3. Domain errors & recovery
calc.Clear();
calc.InputDigit("9");
calc.Negate();
calc.ApplyFunction("√");
AssertTrue(calc.HasError && calc.CurrentInput == "Invalid input", "sqrt(-9) error");
calc.InputDigit("4");
AssertTrue(!calc.HasError && calc.CurrentInput == "4", "recover from error by typing digit");

calc.Clear();
calc.InputDigit("0");
calc.ApplyFunction("log");
AssertTrue(calc.HasError, "log(0) error");

calc.Clear();
Type(calc, "0");
calc.ApplyFunction("ln");
AssertTrue(calc.HasError, "ln(0) error");

calc.Clear();
Type(calc, "5/0=");
AssertTrue(calc.HasError && calc.CurrentInput == "Cannot divide by zero", "5/0 error");

calc.Clear();
Type(calc, "0");
calc.ApplyFunction("1/x");
AssertTrue(calc.HasError && calc.CurrentInput == "Cannot divide by zero", "1/0 error");

// 4. Trig precision & tan(90°)
calc.Clear();
calc.SetRadianMode(false);
Type(calc, "180");
calc.ApplyFunction("sin");
AssertEqual("0", calc.CurrentInput, "sin(180 deg) == 0");

calc.Clear();
Type(calc, "90");
calc.ApplyFunction("cos");
AssertEqual("0", calc.CurrentInput, "cos(90 deg) == 0");

calc.Clear();
Type(calc, "90");
calc.ApplyFunction("tan");
AssertTrue(calc.HasError && calc.CurrentInput == "Undefined", "tan(90 deg) undefined");

// 5. Negate zero never yields "-0"
calc.Clear();
calc.Negate();
AssertEqual("0", calc.CurrentInput, "negate 0 stays 0");

// 6. Backspace & max length
calc.Clear();
Type(calc, "123");
calc.Backspace();
AssertEqual("12", calc.CurrentInput, "backspace 123->12");
calc.Backspace();
calc.Backspace();
AssertEqual("0", calc.CurrentInput, "backspace to 0");

calc.Clear();
for (int i = 0; i < 60; i++) calc.InputDigit("9");
AssertEqual(CalculatorEngine.MaxInputLength, calc.CurrentInput.Length, "max input length capped");

// 7. Factorial bounds
calc.Clear();
Type(calc, "5");
calc.ApplyFunction("n!");
AssertEqual("120", calc.CurrentInput, "5! == 120");
calc.Clear();
Type(calc, "0");
calc.ApplyFunction("n!");
AssertEqual("1", calc.CurrentInput, "0! == 1");
calc.Clear();
Type(calc, "171");
calc.ApplyFunction("n!");
AssertTrue(calc.HasError, "171! errors cleanly");

// 8. Comma-decimal culture safety (de-DE)
var prevCulture = CultureInfo.CurrentCulture;
try
{
    CultureInfo.CurrentCulture = new CultureInfo("de-DE");
    calc.Clear();
    Type(calc, "1.5+2.25=");
    AssertEqual("3.75", calc.CurrentInput, "de-DE locale parses decimal dot accurately");
}
finally
{
    CultureInfo.CurrentCulture = prevCulture;
}

Console.WriteLine($"ALL {passed} ASSERTIONS PASSED!");
