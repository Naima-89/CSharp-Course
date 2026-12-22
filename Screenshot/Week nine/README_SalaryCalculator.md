# Employee Salary Calculator

A C# Windows Forms app (.NET Framework 4.8). The user enters an employee's name, basic salary, overtime hours and bonus. The app checks the input, then shows the gross salary, tax and net salary.

## How to run

1. Open `SalaryCalculator.csproj` in Visual Studio.
2. Press **F5**.
3. Fill in the four boxes and click **Calculate Salary**, or press **Enter**.

## Files

| File | Purpose |
|---|---|
| `SalaryCalculator.csproj` | Project settings; open this in Visual Studio |
| `Program.cs` | Starts the app and opens `Form1` |
| `Form1.cs` | The main code: checks, calculations and results |
| `Form1.Designer.cs` | Creates the controls and sets their properties |

## Controls used

### Input controls

| Control | Type | Use |
|---|---|---|
| `txtEmployeeName` | TextBox | Employee's name |
| `txtBasicSalary` | TextBox | Basic salary (whole number) |
| `txtOvertimeHours` | TextBox | Overtime hours (whole number) |
| `txtBonus` | TextBox | Bonus (whole number) |
| `btnCalculate` | Button | Runs the code when clicked |

### Result controls

| Control | Type | Shows |
|---|---|---|
| `lblGrossSalary` | Label | Salary before tax |
| `lblTax` | Label | Tax amount |
| `lblNetSalary` | Label | Salary after tax |

### Other labels

| Control | Use |
|---|---|
| `lblTitle` | The title "Simple Payroll System" |
| `lblCaption...` (7 labels) | The text beside each input and result, such as `lblCaptionBonus` |

### Properties used

| Property | What it does |
|---|---|
| `Name` | The name you use for the control in code |
| `Text` | The text shown in, or typed into, the control |
| `Location` / `Size` | Position / width and height |
| `Font` / `TextAlign` | Text style / text position inside the control |
| `BackColor` | Background color (the button is yellow-green) |
| `BorderStyle` | Draws a box around the result labels |
| `TabIndex` | The order the **Tab** key moves through the controls |
| `AcceptButton` | A form property: pressing **Enter** clicks `btnCalculate` |
| `StartPosition` | A form property: opens the window in the center of the screen |

## Code explained

The work starts in `btnCalculate_Click`, the event handler that runs when the button is clicked.

### 1. Clear the old results

The three result labels are set to `""`, so old results do not stay if the new input is wrong.

### 2. Check the name

`Trim()` first removes spaces from the start and end. If a check fails, an error appears and `return` stops the method.

| Check | Code | Error if true |
|---|---|---|
| Empty | `name == ""` | Employee name cannot be empty. |
| Contains a digit | `name.Any(char.IsDigit)` | Employee name cannot contain numbers. |
| Does not start with A–Z | `name[0] < 'A' \|\| name[0] > 'Z'` | Employee name must start with a capital letter (A-Z). |
| Shorter than 3 characters | `name.Length < 3` | Employee name must have at least 3 characters. |

- `Any(...)` needs `using System.Linq;`.
- `name[0]` is the first character. The empty check must come first, because an empty name has no first character.

### 3. Convert and check the numbers

```csharp
int basicSalary = int.Parse(txtBasicSalary.Text);
```

A TextBox gives a `string`, and `int.Parse` converts it to a whole number. `ValidateSalary` then checks the ranges:

| Value | Allowed |
|---|---|
| Basic salary | Greater than 0 |
| Overtime hours | 0 to 100 |
| Bonus | 0 to 10,000 |

`&&` means **and**: every condition must be true.

### 4. Calculate

| Result | Formula |
|---|---|
| Overtime pay | overtime hours × 15 |
| Gross salary | basic salary + overtime pay + bonus |
| Tax | gross salary × 0.05 (5%) |
| Net salary | gross salary − tax |

**Example:** basic salary 5000, overtime 10 hours, bonus 200

- Overtime pay = 10 × 15 = 150
- Gross salary = 5000 + 150 + 200 = 5,350
- Tax = 5350 × 0.05 = 267.50
- Net salary = 5350 − 267.50 = 5,082.50

`checked(...)` in `CalculateGrossSalary` causes an error if the sum is too big for an `int`, instead of giving a wrong number.

### 5. Show the results

`DisplayResult` puts the values in the labels. `ToString("N0")` shows commas and no decimals; `ToString("N2")` shows commas and two decimals.

### 6. Handle errors

| Catch block | When it happens | Message |
|---|---|---|
| `FormatException` | A box is empty, or has letters or decimals | Salary, overtime hours and bonus must be whole numbers. |
| `OverflowException` | A number is too big for `int` | The number entered is too large. |

## Methods

| Method | Type | Job |
|---|---|---|
| `ValidateSalary` | returns `bool` | Checks the number ranges |
| `CalculateOvertime` | returns `int` | Overtime pay |
| `CalculateGrossSalary` | returns `int` | Salary before tax |
| `CalculateTax` | returns `double` | 5% tax |
| `CalculateNetSalary` | returns `double` | Salary after tax |
| `DisplayResult` | `void` | Shows the results |
| `ShowError` | `void` | Shows an error message box |
| `AddBonus` | `void`, with `ref` | Practice example, not used by the app |

### AddBonus: ref and default argument

```csharp
private void AddBonus(ref int salary, int bonus = 100)
{
    salary = salary + bonus;
}

int salary = 5000;
AddBonus(ref salary);         // salary is now 5100
AddBonus(ref salary, 200);    // salary is now 5300
```

- `ref` lets the method change the caller's own variable.
- `bonus = 100` is a default argument, used when you leave it out.

No code calls `AddBonus`, so it does not affect the results.

## Example inputs

| Name | Salary | Hours | Bonus | What happens |
|---|---|---|---|---|
| `Ahmed` | 5000 | 10 | 200 | Gross 5,350, Tax 267.50, Net 5,082.50 |
| `Ahmed` | 1000 | 0 | 0 | Gross 1,000, Tax 50.00, Net 950.00 |
| (empty) | 5000 | 10 | 200 | Name cannot be empty |
| `ahmed` | 5000 | 10 | 200 | Must start with a capital letter |
| `Ahmed` | 0 | 10 | 200 | Shows the allowed ranges |
| `Ahmed` | 5000 | 101 | 200 | Shows the allowed ranges |
| `Ahmed` | 50.5 | 10 | 200 | Must be whole numbers |
