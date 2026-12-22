# Chapter 5 Notes, Part 2: Arguments and Return Values

**Modularizing Your Code with Methods** (Starting Out with Visual C#, 6th ed.)

This part covers slides 10–23 (sections 6.3 to 6.5). [Part 1](README_Part1.md) covers what methods are and how to call them.

## 6.3 Passing Arguments to Methods

- **Argument:** the data you pass in when you call a method.
- **Parameter:** the variable in the method header that receives it.

```csharp
private void DisplayValue(int value)      // value is the parameter
{
    MessageBox.Show(value.ToString());
}

DisplayValue(5);                          // 5 is the argument
```

An argument can be a literal, a variable, or an expression:

```csharp
int x = 5;
DisplayValue(x);                  // shows 5
DisplayValue(x * 4);              // shows 20
DisplayValue(int.Parse("700"));   // shows 700
```

### Data types must be compatible

| Parameter type | Accepts | Does not accept |
|---|---|---|
| `string` | `string` | `int`, `double`, `decimal` |
| `int` | `int` | `double`, `decimal` |
| `double` | `double`, `int` | `decimal` |
| `decimal` | `decimal`, `int` | `double` |

### Multiple arguments

Arguments go to parameters **in order**, separated by commas.

```csharp
private void Add(int num1, int num2)
{
    int sum = num1 + num2;
    MessageBox.Show(sum.ToString());
}

Add(10, 20);      // num1 = 10, num2 = 20, shows 30
```

### Named arguments

Write `parameterName: value` to choose which parameter gets each argument. The order then no longer matters.

```csharp
private void ShowName(string firstName, string lastName)
{
    MessageBox.Show(firstName + " " + lastName);
}

ShowName(firstName: "SHUAB", lastName: "DUAD");   // SHUAB DUAD
ShowName(lastName: "DUAD", firstName: "SHUAB");   // SHUAB DUAD
```

### Default arguments

Give a parameter a value in the header, and the caller may leave it out.

```csharp
private void ShowTax(decimal price, decimal taxRate = 0.07m)
{
    decimal tax = price * taxRate;
    MessageBox.Show("The tax is " + tax.ToString("c"));
}

ShowTax(100.0m);          // uses 0.07m, so the tax is 7.00
ShowTax(100.0m, 0.08m);   // overrides it, so the tax is 8.00
```

Parameters with defaults must come after those without.

## 6.4 Passing Arguments by Reference

Normally a parameter gets a **copy** of the argument, so changing it does not affect the caller. A `ref` or `out` parameter refers to the **original variable**, so changes do affect the caller.

### Value or ref: the same method both ways

**By value**

```csharp
private void SetNumber(int number)
{
    number = 99;
}

int x = 100;
SetNumber(x);
MessageBox.Show(x.ToString());    // 100: only the copy changed
```

**By reference**

```csharp
private void SetNumber(ref int number)
{
    number = 99;
}

int x = 100;
SetNumber(ref x);
MessageBox.Show(x.ToString());    // 99: x itself changed
```

Write `ref` in **both** the method header and the call.

### Output parameters

`out` works like `ref`, with two differences:

- The variable does not need a value before the call.
- The method must assign it a value before it finishes.

```csharp
private void SetToZero(out int number)
{
    number = 0;
}

int myVar;               // no value yet
SetToZero(out myVar);    // myVar is now 0
```

### Comparison

| | By value | `ref` | `out` |
|---|---|---|---|
| Method can change the caller's variable | No | Yes | Yes |
| Variable needs a value before the call | Yes | Yes | No |
| Method must assign a value | No | No | Yes |
| Keyword in header and call | None | `ref` | `out` |

## 6.5 Value-Returning Methods

A value-returning method sends a value back to the statement that called it. .NET has many built in:

```csharp
int number = int.Parse("100");    // takes a string, returns an int
```

### Writing your own

```text
AccessModifier DataType MethodName(ParameterList)
{
    statement(s);
    return expression;
}
```

- **DataType:** the type of the returned value: `int`, `double`, `decimal`, `string`, `bool`, etc.
- **ParameterList:** optional.
- **expression:** any value, variable, or expression that has a value.

### The return statement

`return` sends the value back and ends the method. The value must match the method's type.

```csharp
private int Sum(int num1, int num2)
{
    return num1 + num2;
}

private decimal Sum(decimal num1, decimal num2)
{
    return num1 + num2;
}
```

### Storing the returned value

The method does not keep the value after returning it. Save it in a variable if you need it again:

```csharp
int combinedAge = Sum(userAge, friendAge);
```

### Boolean methods

Return `true` or `false`. They are useful for testing a condition.

```csharp
private bool IsEven(int number)
{
    bool numberIsEven;

    if (number % 2 == 0)
    {
        numberIsEven = true;
    }
    else
    {
        numberIsEven = false;
    }

    return numberIsEven;
}

if (IsEven(4))
{
    MessageBox.Show("Even");
}
```

### Returning a string

```csharp
private string FullName(string first, string middle, string last)
{
    return first + " " + middle + " " + last;
}

string fullName = FullName("Mohamed", "Abdullahi", "Ali");   // Mohamed Abdullahi Ali
```

## Corrections to the slides

- **Slides 14 and 23** use curly quotes (`“ ”`) in code. C# needs straight quotes (`" "`), so retype them if you copy from the slides.
- **Slide 17** names its method `Settozero`, but it sets the number to 99. These notes call it `SetNumber`.
- **Slide 18** says an argument "does not have to be a value" before it is passed to `out`. It means the variable does not have to **have** a value.
- **Slide 23** calls `string` a primitive type. The book uses that term, but in C# `string` is technically a reference type.

## Check yourself

1. In `Add(10, 20)`, are `10` and `20` arguments or parameters?
2. Can you pass a `double` to a `decimal` parameter?
3. `x` is 100. A method with a plain `int` parameter sets that parameter to 99. What is `x` after the call?
4. Which keyword lets you pass a variable that has no value yet?
5. What does `IsEven(7)` return?

<details>
<summary>Answers</summary>

1. Arguments. `num1` and `num2` are the parameters.
2. No.
3. Still 100, because the method changed only its copy.
4. `out`.
5. `false`.

</details>

> The Topics slide also lists "6.6 Home Assignment", but the slides contain no assignment questions.
