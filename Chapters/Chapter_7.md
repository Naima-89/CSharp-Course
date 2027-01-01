# Chapter 16: ADO.NET – Study Notes

**Source:** Chapter_16_Ado.NET PowerPoint (C# Programming: From Problem Analysis to Program Design, 4th Edition)

These notes follow the lecture topics and use simple English for revision. They include the chapter introduction, key concepts, detailed explanations, and code examples. Practice questions and practical exercises are not included.

## 1. Introduction to ADO.NET

ADO.NET is a set of classes used to communicate between an application front end and a database. It is used to retrieve, manipulate, and update database data.

ADO.NET supports two modes:

- **Connected mode:** The application keeps a connection to the database while working with data.
- **Disconnected mode:** Data is retrieved into memory so the application can work with it without keeping a continuous database connection.

ADO.NET was designed with disconnected data access in mind.

## 2. ADO.NET Architecture

ADO.NET has two main components:

1. **.NET Framework Data Providers** – communicate with a database or data source.
2. **DataSet** – stores retrieved data in memory.

ADO.NET does not use one universal provider class for every database system. Different providers support different data sources.

## 3. Data Providers

A **Data Provider** is a set of classes that understands how to communicate with a specific data source or database management system.

The four core classes in a data provider are:

| Class | Purpose |
|---|---|
| Connection | Establishes a connection to the database. |
| Command | Executes database commands. |
| DataAdapter | Transfers data between a data source and a DataSet. |
| DataReader | Reads a forward-only stream of data. |

## 4. ADO.NET Namespaces

A namespace groups related classes.

| Namespace | Description |
|---|---|
| `System.Data` | Common data classes such as `DataTable`, `DataSet`, and `DataView`. |
| `System.Data.SqlClient` | Classes for Microsoft SQL Server, such as `SqlCommand`, `SqlConnection`, and `SqlDataAdapter`. |
| `System.Data.Odbc` | Classes for connecting through ODBC drivers. |
| `System.Data.OracleClient` | Classes for connecting to Oracle databases. |
| `System.Data.OleDb` | Classes for connecting to different database systems through OLE DB. |

**Abbreviations**

- ODBC: Open Database Connectivity.
- OLE DB: Object Linking and Embedding Database.

## 5. SqlConnection Object

The `SqlConnection` object provides a connection between a C# application and SQL Server.

Example:

```csharp
using System.Data.SqlClient;

SqlConnection con = new SqlConnection(
    @"Data Source=.\\SQLEXPRESS;
      Initial Catalog=StudentDB;
      Integrated Security=True");
```

### Connection string parameters

| Parameter | Meaning |
|---|---|
| `Data Source` | Identifies the database server. |
| `Initial Catalog` | Specifies the database name. |
| `Integrated Security` | Uses Windows authentication when set to `True` or `SSPI`. |
| `User ID` | SQL Server login username. |
| `Password` | Password for that SQL Server login. |

The lecture also shows SQL Server authentication:

```csharp
SqlConnection con = new SqlConnection(
    "Data Source=PC-Server;" +
    "Initial Catalog=Northwind;" +
    "User ID=YourUserID;" +
    "Password=YourPassword");
```

## 6. SqlCommand Object

The `SqlCommand` object enables an application to execute database commands, modify data, run stored procedures, and send or retrieve parameter information.

### Three execution methods

| Method | What it does | Typical use |
|---|---|---|
| `ExecuteNonQuery()` | Executes a command that does not return result rows. | `INSERT`, `UPDATE`, `DELETE` |
| `ExecuteScalar()` | Returns a single value. | A query returning one value, such as a count |
| `ExecuteReader()` | Returns a result set through a DataReader. | Reading records from a `SELECT` query |

Example:

```csharp
SqlCommand cmd = new SqlCommand(
    "SELECT * FROM Students", con);
```

## 7. SqlDataAdapter Object

A `SqlDataAdapter` acts as a bridge between a DataSet and a data source.

It uses command objects to load data into a DataSet and send changes from the DataSet back to the data source.

Important methods:

- `Fill()` – loads data from the data source into a DataSet.
- `Update()` – sends changes made in the DataSet back to the data source.

**Remember:**

- `Fill()` = database to DataSet.
- `Update()` = DataSet changes back to database.

## 8. SqlDataReader Object

A `SqlDataReader` provides a high-performance stream of data from a data source.

Characteristics:

- **Forward-only:** Reads records in sequence; it does not move backwards.
- **Read-only:** Does not allow the retrieved records to be edited through the reader.
- **Connected:** Requires a live database connection while reading.

Limitations stated in the lecture:

- Data cannot be sorted through the DataReader.
- Data cannot be filtered through the DataReader.
- Data cannot be manipulated through the DataReader because it is read-only and forward-only.

## 9. DataSet Object

A DataSet is a cache of records retrieved from a data source. It may contain one or more tables from the data source.

Important points:

- Data is retrieved into memory.
- It supports disconnected architecture.
- A continuous live connection to the database is not required while working with the cached data.
- A DataAdapter controls the interaction between the DataSet and the actual database.

## 10. Differences Between DataSet and DataReader

| DataSet | DataReader |
|---|---|
| Disconnected architecture. | Connected architecture. |
| Can contain multiple tables or rowsets and relationships. | Provides forward-only, read-only access. |
| Can persist data. | Cannot persist data. |
| Suitable for data retrieved from multiple tables. | Reads data while the connection is live. |
| Slower due to overhead. | Better speed performance. |

**Overhead:** Extra or indirect computing time, memory, bandwidth, or other resources needed to perform a task.

**Persistence:** The state of a system continues to exist beyond the process that created it, usually by storing it in data storage.

## 11. SqlCommandBuilder Object

A `SqlCommandBuilder` is used to generate SQL statements automatically. This reduces the need to write additional SQL statements beyond the initial `SELECT` statement used to retrieve records.

Conditions and limitations from the lecture:

1. It can only be used for DataSets that map to a single database table.
2. The retrieved SQL table must have a primary key.
3. A **primary key** is a value that uniquely identifies a row.

---

## Quick Revision: Important Concepts

- **ADO.NET:** Classes used to communicate between an application and a database.
- **Data Provider:** Classes that communicate with a particular data source.
- **SqlConnection:** Connects to SQL Server.
- **SqlCommand:** Executes database commands.
- **SqlDataAdapter:** Bridge between a DataSet and the database.
- **SqlDataReader:** Connected, forward-only, read-only data access.
- **DataSet:** Disconnected in-memory data.
- **Fill():** Loads data into a DataSet.
- **Update():** Sends DataSet changes back to the database.
- **ExecuteNonQuery():** Executes commands such as INSERT, UPDATE, DELETE.
- **ExecuteScalar():** Returns one value.
- **ExecuteReader():** Returns records through a DataReader.
- **Primary key:** Uniquely identifies a row.
