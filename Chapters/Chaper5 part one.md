# Chapter 5 Notes, Part 1: Method Basics

**Modularizing Your Code with Methods** (Starting Out with Visual C#, 6th ed.)

This part covers slides 1–9 (sections 6.1 and 6.2). [Part 2](README_Part2.md) covers passing data into methods and getting data back.

> The slides number the sections 6.1–6.5 even though this is Chapter 5. These notes keep the slide numbers so you can match them up.

## 6.1 Introduction to Methods

A **method** is a named group of statements that does one task.

- **Divide and conquer:** break a big program into small, manageable pieces.
- **Modularization:** the general term for breaking a program into smaller units of code, such as methods.

Without methods, one event handler holds a long list of statements. With methods, each task gets its own short block.

### Two types of methods

| Type | What it does | Example |
|---|---|---|
| `void` method | Runs its statements, then ends. Returns nothing. | `DisplayMessage();` |
| Value-returning method | Runs its statements, then sends a value back to the caller. | `int n = int.Parse("100");` |

## 6.2 void Methods

### Parts of a method definition

```csharp
private void DisplayMessage()                              // header
{                                                          // body starts
    MessageBox.Show("This is the DisplayMessage method.");
}                                                          // body ends
```

- **Header:** the first line. It gives the access modifier, return type and name.
- **Body:** the statements inside `{ }` that run when the method is called.

### The four parts of the header

| Part | In the example | Meaning |
|---|---|---|
| Access modifier | `private` | Who can call the method |
| Return type | `void` | Whether a value is returned, and its type |
| Method name | `DisplayMessage` | The method's identifier, written in PascalCase |
| Parentheses | `()` | Always follow the name |

**Access modifiers**

- `private`: only code inside the same class can call it.
- `public`: code outside the class can call it too.

### Where to write methods

Methods belong inside a class. In this book, that is the `Form1` class:

```csharp
namespace Example
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Write your methods here, inside Form1
    }
}
```

### Calling a method

Defining a method does not run it. It runs only when it is **called**: write its name followed by parentheses.

```csharp
private void goButton_Click(object sender, EventArgs e)
{
    MessageBox.Show("This is the goButton_Click method.");
    DisplayMessage();      // method call
}

private void DisplayMessage()
{
    MessageBox.Show("This is the DisplayMessage method.");
}
```

Clicking the button shows the `goButton_Click` message first, then the `DisplayMessage` message.

**Event handler or method?** An event handler runs when an event happens, such as a click. Your own methods run when a call statement reaches them.

### Return point

The **return point** is the memory address the program goes back to after a method ends.

```csharp
MessageBox.Show("Start");
SayHello();                  // method call
MessageBox.Show("End");      // the program continues here
```

1. "Start" is shown.
2. At `SayHello()`, the system saves the return point.
3. It jumps into `SayHello()` and runs the body.
4. When the method ends, it jumps back to the return point.
5. "End" is shown.

### Top-down design

A technique for breaking an algorithm into methods:

1. Break the overall task into subtasks.
2. Break each subtask down further, until nothing more can be split.
3. Write each subtask as a method.

**Example: Make Tea**

- Boil water
  - Put water in the kettle
  - Turn on the kettle
  - Wait until it boils
- Add tea
- Add milk
- Serve

```csharp
void BoilWater() { /* ... */ }
void AddTea()    { /* ... */ }
void AddMilk()   { /* ... */ }
void Serve()     { /* ... */ }
```

## Corrections to the slides

- **Slide 5** says Pascal case is "aka camelCase". They are different: PascalCase starts with a capital (`DisplayMessage`), camelCase starts with a small letter (`userAge`). C# methods use PascalCase.
- **Slide 8** says the return point is the location of `MessageBox.Show("Start")`. That line has already run. The program returns to just after the `SayHello()` call and continues with "End". The slide's first line is also missing its semicolon.

## Check yourself

1. What is the difference between a `void` method and a value-returning method?
2. Name the four parts of a method header.
3. Can code in another class call a `private` method directly?
4. What makes a method run?

<details>
<summary>Answers</summary>

1. A `void` method returns nothing; a value-returning method sends a value back to the caller.
2. Access modifier, return type, method name, parentheses.
3. No, only code inside the same class can.
4. A method call statement, such as `DisplayMessage();`.

</details>
