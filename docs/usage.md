# Usage

## Requirements

- Windows OS (for the WinForms GUI)
- .NET 10 SDK

## Build, Run & Test

```bash
dotnet build
dotnet run
dotnet run --project tests/CalculatorEngineTests
```

## Keyboard Shortcuts

| Key | Action |
| --- | --- |
| `0`–`9` | Number input |
| `+` `-` `*` `/` `^` | Operators (`^` = `xʸ`) |
| `.` or `,` | Decimal point |
| `=` or `Enter` | Calculate (repeat `=` to re-apply last op) |
| `Esc` | Clear all (`C`) |
| `Delete` | Clear entry (`CE`) |
| `Backspace` | Delete last digit (`⌫`) |
| `%` | Percentage |
| `p` | π |
| `e` | Euler's number (`e`) |
| `!` | Factorial (`n!`) |

## Structure

- `CalculatorEngine.cs` — Pure, culture-invariant calculation engine and state machine
- `Form1.cs` — Dark-theme WinForms UI and keyboard routing
- `Form1.Designer.cs` — Designer boilerplate
- `Program.cs` — Application entry point
- `tests/CalculatorEngineTests/` — Stress and edge-case test runner
