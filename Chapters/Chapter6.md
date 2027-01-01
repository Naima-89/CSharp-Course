# Chapter 6: Arrays and Lists

**Textbook:** Starting Out with Visual C#, Sixth Edition, Global Edition  
**Chapter topic:** Arrays and Lists

## Chapter overview

This chapter explains how C# stores and processes groups of data. It covers value types and reference types, one-dimensional arrays, loops, files and arrays, passing arrays to methods, sorting and searching, multidimensional arrays, jagged arrays, the `List<T>` collection, and the `ImageList` control.

## 7.1 Value Types and Reference Types

C# and .NET data types are commonly grouped into two categories.

### Value types

- A value-type variable directly stores its data.
- Examples include `int`, `double`, and `bool`.
- When a value is copied to another variable, the value is duplicated.
- Each variable has its own independent value.

Example:

```csharp
int x = 10;
int y = x;

y = 20;

Console.WriteLine(x); // 10
Console.WriteLine(y); // 20
```

Changing `y` does not change `x`.

### Reference types

- A reference-type variable refers to an object in memory.
- The variable stores a reference to the object, rather than directly storing the object's data.
- Two reference variables can refer to the same object.
- Arrays and objects created from classes are reference types.

Example:

```csharp
Random rand = new Random();
```

- `Random rand` declares a reference variable.
- `new Random()` creates a `Random` object.
- The reference returned by `new` is assigned to `rand`.

**Remember:** A value variable holds a value. A reference variable points to an object.

## 7.2 Array Basics

### What is an array?

An array stores a group of items of the same data type. It lets a program work with many related values using one variable name.

For example, instead of declaring five separate variables for five scores, you can store all five scores in one array.

### Declaring and creating an array

General form:

```csharp
dataType[] arrayName;
```

Creating an array:

```csharp
arrayName = new dataType[size];
```

Both steps can be combined:

```csharp
int[] numbers = new int[6];
```

This creates an integer array with six elements.

You can also use `var` inside a method:

```csharp
var numbersArray = new int[6];
```

### Array elements and indexes

- Each storage location in an array is called an **element**.
- Each element is identified by an **index** (also called a subscript).
- Indexes start at `0`, not `1`.
- The last index is the array size minus one.

For an array with five elements:

| Index | 0 | 1 | 2 | 3 | 4 |
|---|---:|---:|---:|---:|---:|
| Element | First | Second | Third | Fourth | Fifth |

Example:

```csharp
int[] scores = new int[3];

scores[0] = 70;
scores[1] = 85;
scores[2] = 90;

Console.WriteLine(scores[1]); // 85
```

When a numeric array is created, its elements are initialized to `0` by default.

### Initializing an array

An array can be initialized when it is declared.

```csharp
int[] numbers = { 10, 20, 30 };
```

The following is another form:

```csharp
int[] numbers = new int[] { 10, 20, 30 };
```

Both create an array containing three values.

### Using a loop with an array

A `for` loop is useful for processing each element.

```csharp
int[] numbers = new int[4];

for (int i = 0; i < numbers.Length; i++)
{
    numbers[i] = 99;
}
```

The loop starts at index `0` and continues while `i` is less than the array's length.

**Important:** Do not access an index outside the array's valid range. Doing so causes an `IndexOutOfRangeException` at runtime.

### The Length property

The `Length` property returns the total number of elements in an array.

```csharp
int[] numbers = { 10, 20, 30, 40, 50 };

Console.WriteLine(numbers.Length); // 5
```

Using `Length` in a loop helps avoid hard-coding the array size.

```csharp
for (int i = 0; i < numbers.Length; i++)
{
    Console.WriteLine(numbers[i]);
}
```

### The foreach loop

The `foreach` loop processes each item in an array without using an index.

General form:

```csharp
foreach (dataType item in arrayName)
{
    // statements
}
```

Example:

```csharp
int[] numbers = { 10, 20, 30 };

foreach (int number in numbers)
{
    Console.WriteLine(number);
}
```

The iteration variable (`number`) receives each array value in turn. It is intended for reading the elements, not changing the array elements through that variable.

### for loop compared with foreach

| `for` loop | `foreach` loop |
|---|---|
| Uses an index | Does not require an index |
| Can access a specific position | Visits each item in sequence |
| Useful when you need to change elements by index | Useful for reading or processing every item |

## 7.3 Working with Files and Arrays

Arrays can be used with files. A program can write an array's contents to a file or read values from a file and store them in an array.

The chapter introduces these two tasks:

1. **Writing:** Save the contents of an array in a file.
2. **Reading:** Read values from a file and place them into an array.

The exact file-reading and file-writing code should follow the file format and instructions used in the exercise.

## 7.4 Passing Arrays as Arguments to Methods

An entire array can be passed to a method as one argument. A method can then process the array's elements.

Example:

```csharp
static void DisplayNumbers(int[] values)
{
    foreach (int value in values)
    {
        Console.WriteLine(value);
    }
}

static void Main()
{
    int[] numbers = { 5, 10, 15 };
    DisplayNumbers(numbers);
}
```

The method parameter `int[] values` indicates that the method receives an integer array.

An individual array element can also be passed to a method:

```csharp
static void DisplayNumber(int number)
{
    Console.WriteLine(number);
}

// Call:
DisplayNumber(numbers[0]);
```

### Finding the highest value

A common algorithm for finding the largest array value is:

1. Create a variable to store the highest value.
2. Initially assign the first element to that variable.
3. Start checking from the second element (index `1`).
4. Compare each element with the current highest value.
5. If an element is larger, update the highest-value variable.
6. After the loop, the variable contains the largest value.

Example:

```csharp
int[] numbers = { 12, 45, 8, 30 };
int max = numbers[0];

for (int i = 1; i < numbers.Length; i++)
{
    if (numbers[i] > max)
    {
        max = numbers[i];
    }
}

Console.WriteLine("Highest: " + max); // 45
```

### Finding the lowest value

The same approach can find the smallest value. Start with the first element and update the variable whenever a smaller value is found.

```csharp
int[] numbers = { 12, 45, 8, 30 };
int min = numbers[0];

for (int i = 1; i < numbers.Length; i++)
{
    if (numbers[i] < min)
    {
        min = numbers[i];
    }
}

Console.WriteLine("Lowest: " + min); // 8
```

## 7.5 Advanced Algorithms for Sorting and Searching Arrays

### Selection sort

Selection sort repeatedly finds the smallest value in the unsorted part of an array and moves it to the next correct position.

Basic process:

1. Find the smallest value in the array.
2. Swap it with the value at index `0`.
3. Find the smallest value in the remaining unsorted part.
4. Swap it with the value at index `1`.
5. Continue until the values are in order.

A swap uses a temporary variable so that neither value is lost:

```csharp
int temp = numbers[i];
numbers[i] = numbers[minIndex];
numbers[minIndex] = temp;
```

### Binary search

Binary search is normally more efficient than sequential search, but the array must be sorted first.

Basic idea:

1. Set the low and high positions.
2. Find the middle position.
3. Compare the middle value with the target.
4. If they are equal, the target is found.
5. If the target is smaller, continue in the lower half.
6. If the target is larger, continue in the upper half.
7. Repeat until the value is found or no search area remains.

**Remember:** Binary search requires sorted data.

## 7.6 Two-Dimensional Arrays

A two-dimensional (2D) array stores data in rows and columns. It can be pictured as a table.

- A row runs horizontally.
- A column runs vertically.
- Row and column indexes start at `0`.
- Each element has two indexes: one for its row and one for its column.

### Declaring a 2D array

General form:

```csharp
dataType[,] arrayName = new dataType[rows, columns];
```

Example:

```csharp
int[,] scores = new int[3, 4];
```

This creates an array with three rows and four columns.

### Accessing and assigning elements

Use the row index first and the column index second:

```csharp
scores[0, 0] = 71;
scores[0, 1] = 67;
scores[1, 0] = 54;
```

Example table:

| Row / Column | Column 0 | Column 1 | Column 2 | Column 3 |
|---|---:|---:|---:|---:|
| Row 0 | 71 | 67 | 45 | 82 |
| Row 1 | 54 | 87 | 90 | 68 |
| Row 2 | 80 | 75 | 39 | 61 |

### Initializing a 2D array

```csharp
int[,] values =
{
    { 1, 2, 3 },
    { 4, 5, 6 },
    { 7, 8, 9 }
};
```

### Nested loops

Nested loops are commonly used to process every element in a 2D array. The outer loop processes rows, and the inner loop processes columns.

```csharp
for (int row = 0; row < values.GetLength(0); row++)
{
    for (int col = 0; col < values.GetLength(1); col++)
    {
        Console.WriteLine(values[row, col]);
    }
}
```

### Length and GetLength

- `Length` returns the total number of elements in the 2D array.
- `GetLength(0)` returns the number of rows.
- `GetLength(1)` returns the number of columns.

Example:

```csharp
int[,] values =
{
    { 1, 2, 3 },
    { 4, 5, 6 }
};

Console.WriteLine(values.Length);        // 6
Console.WriteLine(values.GetLength(0));  // 2 rows
Console.WriteLine(values.GetLength(1));  // 3 columns
```

### Passing a 2D array to a method

The method parameter must be declared as a 2D array.

```csharp
private void DisplayArray(string[,] array)
{
    for (int row = 0; row < array.GetLength(0); row++)
    {
        for (int col = 0; col < array.GetLength(1); col++)
        {
            Console.WriteLine(array[row, col]);
        }
    }
}
```

## 7.7 Jagged Arrays

A jagged array is an array whose elements are arrays. Its rows can have different lengths.

Example:

```csharp
int[][] numbers = new int[3][];

numbers[0] = new int[] { 1, 2 };
numbers[1] = new int[] { 3, 4, 5 };
numbers[2] = new int[] { 6 };
```

The rows have different numbers of elements.

Access an element using two sets of brackets:

```csharp
Console.WriteLine(numbers[1][2]); // 5
```

### Processing a jagged array

- The outer array's `Length` gives the number of rows.
- Each individual row has its own `Length`, which gives the number of elements in that row.
- Nested loops can process all values.

```csharp
for (int row = 0; row < numbers.Length; row++)
{
    for (int col = 0; col < numbers[row].Length; col++)
    {
        Console.WriteLine(numbers[row][col]);
    }
}
```

### 2D array vs jagged array

| 2D array | Jagged array |
|---|---|
| Uses `[,]` | Uses `[][]` |
| Has rows and columns in one rectangular array | Is an array of separate arrays |
| Each row has the same number of columns | Rows can have different lengths |
| Access: `array[row, col]` | Access: `array[row][col]` |

## 7.8 The List Collection

A `List<T>` is a .NET collection similar to an array, but it has some advantages:

- You do not need to declare its size in advance.
- Its size adjusts automatically.
- You can add items.
- You can insert items at a chosen position.
- You can remove items.

The `T` represents the data type stored in the list.

### Creating a List

```csharp
List<int> numberList = new List<int>();
```

Using `var`:

```csharp
var numberList = new List<int>();
```

A list of strings:

```csharp
List<string> names = new List<string>();
```

### Initializing a List

```csharp
List<int> numberList = new List<int>() { 1, 2, 3 };

var nameList = new List<string>()
{
    "Kris", "Nina", "Ravi"
};
```

### Add method

`Add` places a new item at the end of the list.

```csharp
List<int> numbers = new List<int>();

numbers.Add(10);
numbers.Add(20);
numbers.Add(30);
```

### Insert method

`Insert` places an item at a specified index.

```csharp
List<string> names = new List<string>()
{
    "Kris", "Nina", "Ravi"
};

names.Insert(1, "Ali");
```

The item `"Ali"` is inserted at index `1`.

### Remove and RemoveAt methods

- `Remove(value)` removes an item by its value.
- `RemoveAt(index)` removes an item at a specified index.

```csharp
List<string> names = new List<string>()
{
    "Kris", "Nina", "Ravi"
};

names.Remove("Nina");
names.RemoveAt(0);
```

### The Count property

`Count` returns the number of items currently stored in a list.

```csharp
var numbers = new List<int>() { 1, 2, 3 };

Console.WriteLine(numbers.Count); // 3
```

**Do not confuse:**
- Array: use `Length`.
- List: use `Count`.

## 7.9 The ImageList Control

The `ImageList` control is a container that stores multiple images. An image can be selected using its index and displayed in a `PictureBox` control.

The `ImageList` control is available in the Components section of the Visual Studio Toolbox.

Guidelines from the chapter:

- All images should be the same size.
- Images must not be larger than 256 × 256 pixels.
- All images should use the same image format, such as `.bmp` or `.jpg`.

## Important terms

| Term | Meaning |
|---|---|
| Value type | A type whose variable directly stores a value |
| Reference type | A type whose variable refers to an object |
| Array | A collection of elements of the same data type |
| Element | One item stored in an array |
| Index / subscript | The position number used to access an array element |
| `Length` | The total number of elements in an array |
| `foreach` | A loop that processes each item in a collection |
| Selection sort | A sorting method that repeatedly selects the smallest remaining value |
| Binary search | A search method that repeatedly divides a sorted search area in half |
| 2D array | An array organized in rows and columns |
| Jagged array | An array containing other arrays that may have different lengths |
| `List<T>` | A resizable collection of items of one specified type |
| `Add()` | Adds an item to the end of a list |
| `Insert()` | Adds an item at a specified list index |
| `Remove()` | Removes an item by value |
| `RemoveAt()` | Removes an item by index |
| `Count` | Number of items in a list |
| `ImageList` | A Windows Forms control that stores a collection of images |

## Review questions and answers

### 1. What is an array?
An array is a collection that stores multiple items of the same data type under one variable name.

### 2. What is the first index of an array?
The first index is `0`.

### 3. How do you get the number of elements in an array?
Use the `Length` property.

### 4. What happens if you use an invalid array index?
The program can throw an `IndexOutOfRangeException` at runtime.

### 5. What is the difference between `for` and `foreach`?
A `for` loop can use an index to access elements. A `foreach` loop visits each item without requiring an index.

### 6. Can an array be passed to a method?
Yes. An array can be passed as one method argument, with a matching array parameter type.

### 7. What does selection sort do?
It repeatedly finds the smallest value in the unsorted part and moves it to the next correct position.

### 8. What condition is required for binary search?
The array must be sorted.

### 9. What is a two-dimensional array?
It is an array organized into rows and columns.

### 10. What does `GetLength(0)` return?
The number of rows in a two-dimensional array.

### 11. What does `GetLength(1)` return?
The number of columns in a two-dimensional array.

### 12. What is a jagged array?
It is an array of arrays, where each row can have a different length.

### 13. What is the advantage of a List over an array?
A List can automatically change size, and items can be added, inserted, or removed.

### 14. What is the difference between `Remove` and `RemoveAt`?
`Remove` uses an item's value. `RemoveAt` uses its index.

### 15. What does the `Count` property return?
It returns the number of items currently stored in a List.

### 16. What is the purpose of an ImageList control?
It stores multiple images so they can be selected and displayed in controls such as a PictureBox.

## Quick revision: important C# syntax

```csharp
// Declare and create an array
int[] numbers = new int[5];

// Initialize an array
int[] scores = { 70, 80, 90 };

// Access an array element
Console.WriteLine(scores[0]);

// Array size
Console.WriteLine(scores.Length);

// for loop
for (int i = 0; i < scores.Length; i++)
{
    Console.WriteLine(scores[i]);
}

// foreach loop
foreach (int score in scores)
{
    Console.WriteLine(score);
}

// Create a 2D array
int[,] table = new int[2, 3];

// Access a 2D array element
table[0, 1] = 50;

// Get rows and columns
int rows = table.GetLength(0);
int columns = table.GetLength(1);

// Create a jagged array
int[][] groups = new int[2][];
groups[0] = new int[] { 1, 2 };
groups[1] = new int[] { 3, 4, 5 };

// Create and use a List
List<int> list = new List<int>();
list.Add(10);
list.Insert(0, 5);
list.Remove(10);
list.RemoveAt(0);

// Number of items in a List
Console.WriteLine(list.Count);
```

## Final chapter reminders

- Array indexes begin at `0`.
- The last valid array index is `Length - 1`.
- Use `Length` for arrays and `Count` for Lists.
- Use `GetLength(0)` for 2D-array rows and `GetLength(1)` for columns.
- Use `array[row, column]` for a rectangular 2D array.
- Use `array[row][column]` for a jagged array.
- Binary search requires sorted data.
- A List can grow or shrink as items are added or removed.
