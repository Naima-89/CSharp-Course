# Student CRUD Example

A C# Windows Forms app (.NET Framework 4.7.2) connected to a SQL Server database. The user can read, insert and update students in a `Students` table.

CRUD means **C**reate, **R**ead, **U**pdate, **D**elete. The **Delete** button is on the form, but it has no code yet.

![The form](<WhatsApp Image 2027-01-01 at 13.19.28.jpeg>)

## How to run

1. In SQL Server, create the table in your database:

   ```sql
   CREATE TABLE Students (
       id INT PRIMARY KEY,
       fullname NVARCHAR(100),
       Mobile NVARCHAR(20)
   );
   ```

   The column types are a suggestion. Keep the columns in this order, because the insert query depends on it.

2. Open `CrudExample/CrudExample.csproj` in Visual Studio.
3. In `Form1.cs`, change the connection string to match your computer:

   ```csharp
   string connection = "Data Source=Desktop;Initial Catalog=YourDatabaseName;Integrated Security=True";
   ```

   | Part | Meaning |
   |---|---|
   | `Data Source` | Your SQL Server name |
   | `Initial Catalog` | Your database name |
   | `Integrated Security=True` | Log in with your Windows account |

4. Press **F5**.

## Files

| File | Purpose |
|---|---|
| `CrudExample/CrudExample.csproj` | Project settings; open this in Visual Studio |
| `CrudExample/Program.cs` | Starts the app and opens `Form1` |
| `CrudExample/Form1.cs` | The main code: read, insert and update |
| `CrudExample/Form1.Designer.cs` | Code Visual Studio creates when you design the form |

## Controls used

| Control | Type | Use |
|---|---|---|
| `textBox1` | TextBox | Student ID |
| `textBox2` | TextBox | Full name |
| `textBox3` | TextBox | Mobile number |
| `button1` | Button | **Read**: shows all students |
| `button2` | Button | **Insert**: adds a student |
| `button3` | Button | **Update**: changes a student |
| `button4` | Button | **Delete**: no code yet |
| `dataGridView1` | DataGridView | Shows the students in a table |

## Code explained

### 1. Read (`button1_Click`)

```csharp
SqlDataAdapter da = new SqlDataAdapter(query, conn);
DataTable dt = new DataTable();
da.Fill(dt);
dataGridView1.DataSource = dt;
```

`SqlDataAdapter` runs `SELECT * FROM Students`, `Fill` puts the rows in a `DataTable`, and `DataSource` shows them in the grid. `Fill` opens and closes the connection itself, so there is no `conn.Open()` here.

### 2. Insert (`button2_Click`)

```sql
INSERT INTO Students values (@id,@fullname,@Mobile)
```

The values come from the three text boxes. `ExecuteNonQuery()` runs the query, then the message "Waala xareeyay xogtaan" (this data has been saved) appears.

### 3. Update (`button3_Click`)

```sql
Update Students set fullname=@fullname, Mobile=@Mobile where id=@id
```

`where id=@id` means only the student with that ID changes. `ExecuteNonQuery()` returns the number of rows changed:

| Rows | Message | Meaning |
|---|---|---|
| More than 0 | Xogta waa la cusbooneysiiyay | The data has been updated |
| 0 | Ma jiro xog la cusbooneysiiyay | No data was updated (the ID was not found) |

### Why use parameters?

```csharp
cmd.Parameters.AddWithValue("@id", textBox1.Text);
```

Parameters send the value separately from the SQL text. This protects the app from **SQL injection**.

### Main classes

| Class | Job |
|---|---|
| `SqlConnection` | Connects to the database |
| `SqlCommand` | Runs a SQL query |
| `SqlDataAdapter` | Gets data from the database |
| `DataTable` | Holds the data in memory |

These SQL classes need `using System.Data.SqlClient;`, and `DataTable` needs `using System.Data;`.

## Example

| Step | ID | Fullname | Mobile | Click | What happens |
|---|---|---|---|---|---|
| 1 | 1 | Ahmed Ali | 0610000000 | **Insert** | The student is saved |
| 2 | | | | **Read** | The student appears in the grid |
| 3 | 1 | Ahmed Omar | 0611111111 | **Update** | The student is changed |
| 4 | 99 | Ahmed Omar | 0611111111 | **Update** | No data was updated |

The grid does not refresh by itself. Click **Read** again to see changes.

## To improve

- Add code for the **Delete** button.
- Add `try` / `catch`, so a wrong connection string, repeated ID or wrong input shows a clear message.
- Check that the text boxes are not empty before inserting or updating.
