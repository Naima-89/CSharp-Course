# Student Result Calculator

A C# Windows Forms app (.NET Framework 4.7.2). The user enters a student's name and three marks, then clicks **Calculate Result**.

The app checks the input, then shows the total, average, grade and result status.

## How to run

1. Open `Student.sln` in Visual Studio.
2. Press **F5**.
3. Enter the name and marks, then click **Calculate Result**.

If all the input is valid, the results appear in the green panel.

## Files

| File | Purpose |
|---|---|
| `Student.sln` | Opens the project in Visual Studio |
| `Student/Program.cs` | Starts the app and opens `Form1` |
| `Student/Form1.cs` | The code you write: what happens on a click |
| `Student/Form1.Designer.cs` | Code Visual Studio creates when you design the form |

## Controls used

### Input controls

| Control | Type | Use |
|---|---|---|
| `txtStudentName` | TextBox | Student's full name |
| `txtProgramming` | TextBox | Programming mark |
| `txtDatabase` | TextBox | Database mark |
| `txtNetworking` | TextBox | Networking mark |
| `btnCakculate` | Button | Runs the code when clicked |

### Result controls

These are inside `panel1`, a green **Panel** that groups the results together.

| Caption label | Result label | Shows |
|---|---|---|
| `lebel4` "Total Marks:" | `LblToatl` | Total of the three marks |
| `lebel5` "Average:" | `lblAverage` | Average mark |
| `lebel6` "Grade:" | `lblGarde` | Grade |
| `lblSt` "Result Status:" | `lblStatus` | Pass or Fail |

### Other labels

| Control | Use |
|---|---|
| `label1`, `label3`, `label2`, `label6` | Captions beside the four text boxes |
| `label4` | Blue bar across the top (no text) |
| `label5` | Small title on the blue bar |
| `label7` | Large title |

### Properties used

| Property | What it does |
|---|---|
| `Name` | The name you use for the control in code |
| `Text` | The text shown in, or typed into, the control |
| `BackColor` / `ForeColor` | Background color / text color |
| `Font` | Text style and size |
| `Location` / `Size` | Position / width and height |
| `Multiline` | Lets a TextBox hold more than one line |
| `AutoSize` | Makes a Label resize to fit its text |

## Code explained

The work starts in `btnCakculate_Click`, the event handler that runs when the button is clicked. It first calls `ClearResults()` so old results do not stay on the form, then calls small methods for each task.

### 1. Read the marks

```csharp
double programming, database, networking;
programming = double.Parse(txtProgramming.Text);
database = double.Parse(txtDatabase.Text);
networking = double.Parse((string)txtNetworking.Text);
```

A TextBox always gives a `string`. `double.Parse` converts it to a number. The `(string)` cast is not needed, because `Text` is already a string.

### 2. Read the name

```csharp
string fullName;
fullName = txtStudentName.Text.Trim();
```

`Trim()` removes spaces from the start and end.

### 3. Check the name

The checks run in this order. If one fails, a message appears and `return` stops the method.

| Check | Code | Message |
|---|---|---|
| Name is empty | `fullName == ""` | "fadklan soo gali magacaa" (please enter your name) |
| Name contains a digit | `fullName.Any(char.IsDigit)` | "fullname is not allowed numbers" |
| First letter is not a capital | `!char.IsUpper(fullName[0])` | "first letetr is uppercase" |
| Shorter than 12 characters | `fullName.Length < 12` | "Please enter fullname" |

- `Any(char.IsDigit)` is true if at least one character is a digit. It needs `using System.Linq;`.
- `fullName[0]` is the first character. The empty check must come first, because an empty name has no first character.

### 4. Check the marks

`IsValidMark` is a Boolean method. It returns `true` if the mark is from 0 to 100:

```csharp
private bool IsValidMark(double mark)
{
    return mark >= 0 && mark <= 100;
}
```

If any mark is outside the range, the message "Marks must be between 0 and 100" appears.

### 5. Calculate and show the results

```csharp
double total = CalculateTotal(programming, database, networking);
double average = total / 3;

LblToatl.Text = total.ToString("0.##");
lblAverage.Text = average.ToString("0.00");
lblGarde.Text = GetGrade(average);
lblStatus.Text = GetStatus(average);
```

`ToString` turns a number into text for the label. `"0.00"` always shows two decimal places.

| Method | Returns |
|---|---|
| `CalculateTotal` | Sum of the three marks (`double`) |
| `GetGrade` | Letter grade (`string`) |
| `GetStatus` | "Pass" or "Fail" (`string`) |

| Average | Grade | Status |
|---|---|---|
| 90 or more | A | Pass |
| 80 to below 90 | B | Pass |
| 70 to below 80 | C | Pass |
| 60 to below 70 | D | Pass |
| Below 60 | F | Fail |

To use different rules, change the numbers in `GetGrade` and `GetStatus`.

### 6. Handle errors

```csharp
try
{
    // read and check the input, then show the results
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message);
    MessageBox.Show("marks waxaa loo ogalahy double kaliye");
}
```

If a mark is empty or not a number, `double.Parse` throws an error. `catch` stops the app from crashing and shows two messages: the system error, then "marks only accept double values".

The marks are read before the name, so a wrong mark is reported before a wrong name.

### Empty event handlers

`Form1_Load` and `label8_Click` have no code inside. They are connected to the form and to `lblAverage`, so do not delete them from `Form1.cs` without also removing those events in the designer.

## Example inputs

| Name | Marks | What happens |
|---|---|---|
| (empty) | 80, 70, 90 | Asks for the name |
| `Ali5` | 80, 70, 90 | Numbers are not allowed |
| `mohamed abdullahi` | 80, 70, 90 | First letter must be a capital |
| `Ali Omar` | 80, 70, 90 | Asks for the full name (only 8 characters) |
| `Mohamed Abdullahi Ali` | `abc`, 70, 90 | Shows the two error messages |
| `Mohamed Abdullahi Ali` | 80, 70, 90 | Total 240, Average 80.00, Grade B, Pass |
| `Mohamed Abdullahi Ali` | 101, 70, 90 | Marks must be between 0 and 100 |

## Spelling to fix

| Where | Now | Should be |
|---|---|---|
| `label5` and `label7` text | Student Resul Calculator | Student Result Calculator |
| Message | first letetr is uppercase | First letter must be uppercase |
| Control names | `btnCakculate`, `LblToatl`, `lblGarde`, `lebel4`–`lebel6` | `btnCalculate`, `lblTotal`, `lblGrade`, `label…` |

Rename controls with the **(Name)** property in the Visual Studio designer, so that the designer code is updated too.
