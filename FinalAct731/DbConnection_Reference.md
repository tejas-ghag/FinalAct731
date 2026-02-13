# DbConnection Class Reference

## Overview

`DbConnection` is a utility class that provides reusable database access methods with parameterized queries for SQL injection prevention.

**Location**: `FinalAct731/DbConnection.cs`  
**Namespace**: `FinalAct731`  
**Access Level**: `public` (static methods only)

## Connection String

Configured in `Web.config`:

```xml
<connectionStrings>
  <add name="AskDoubtCS" 
       connectionString="Server=.;Database=AskDoubtDB;Integrated Security=true;" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

## Methods

### 1. GetConnection()

Returns a new SQL connection object.

```csharp
public static SqlConnection GetConnection()
```

**Returns**: `SqlConnection` - A new connection to the database

**Usage**:
```csharp
SqlConnection conn = DbConnection.GetConnection();
// Use conn for operations
conn.Dispose(); // or use 'using' statement
```

**Note**: Use `using` statement to ensure proper disposal.

---

### 2. ExecuteQuery()

Executes a SELECT query and returns results as a DataTable.

```csharp
public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
```

**Parameters**:
- `query` (string) - SQL SELECT query with @parameters
- `parameters` (SqlParameter[], optional) - Query parameters for security

**Returns**: `DataTable` - Results from the query

**Throws**: `Exception` - If database operation fails

**Usage Examples**:

```csharp
// Without parameters
string query = "SELECT * FROM Users";
DataTable dt = DbConnection.ExecuteQuery(query);

// With parameters
string query = "SELECT * FROM Posts WHERE UserId = @UserId";
SqlParameter[] parameters = { new SqlParameter("@UserId", userId) };
DataTable dt = DbConnection.ExecuteQuery(query, parameters);

// Bind to GridView
gvPosts.DataSource = dt;
gvPosts.DataBind();

// Loop through rows
foreach (DataRow row in dt.Rows)
{
    string title = row["Title"].ToString();
}
```

---

### 3. ExecuteNonQuery()

Executes INSERT, UPDATE, or DELETE queries.

```csharp
public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
```

**Parameters**:
- `query` (string) - SQL INSERT/UPDATE/DELETE query with @parameters
- `parameters` (SqlParameter[], optional) - Query parameters for security

**Returns**: `int` - Number of rows affected

**Throws**: `Exception` - If database operation fails

**Usage Examples**:

```csharp
// INSERT example
string query = "INSERT INTO Users (Username, Password, Role) VALUES (@Username, @Password, @Role)";
SqlParameter[] parameters = {
    new SqlParameter("@Username", "john"),
    new SqlParameter("@Password", "pass123"),
    new SqlParameter("@Role", "Peer")
};
int rowsAffected = DbConnection.ExecuteNonQuery(query, parameters);
if (rowsAffected > 0)
{
    Response.Write("User created successfully");
}

// UPDATE example
string query = "UPDATE Posts SET Likes = Likes + 1 WHERE PostId = @PostId";
SqlParameter[] parameters = { new SqlParameter("@PostId", postId) };
DbConnection.ExecuteNonQuery(query, parameters);

// DELETE example
string query = "DELETE FROM Comments WHERE CommentId = @CommentId";
SqlParameter[] parameters = { new SqlParameter("@CommentId", commentId) };
DbConnection.ExecuteNonQuery(query, parameters);
```

---

### 4. ExecuteScalar()

Executes a query that returns a single value (like COUNT, SUM, or first column).

```csharp
public static object ExecuteScalar(string query, SqlParameter[] parameters = null)
```

**Parameters**:
- `query` (string) - SQL query returning single value with @parameters
- `parameters` (SqlParameter[], optional) - Query parameters for security

**Returns**: `object` - Single value or null if no results

**Throws**: `Exception` - If database operation fails

**Usage Examples**:

```csharp
// Check if username exists
string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
SqlParameter[] parameters = { new SqlParameter("@Username", username) };
object result = DbConnection.ExecuteScalar(query, parameters);
int count = (int)result;
if (count > 0)
{
    lblError.Text = "Username already exists";
}

// Get user ID for login
string query = "SELECT UserId FROM Users WHERE Username = @Username AND Password = @Password";
SqlParameter[] parameters = {
    new SqlParameter("@Username", username),
    new SqlParameter("@Password", password)
};
object userId = DbConnection.ExecuteScalar(query, parameters);
if (userId != null)
{
    Session["UserId"] = userId;
}

// Get total likes on a post
string query = "SELECT SUM(Likes) FROM Posts";
object totalLikes = DbConnection.ExecuteScalar(query);
```

---

## Security - Parameterized Queries

All methods use parameterized queries to prevent SQL injection.

**Correct Usage**:
```csharp
// Safe - uses parameters
string query = "SELECT * FROM Users WHERE Username = @Username";
SqlParameter[] parameters = { new SqlParameter("@Username", username) };
DataTable dt = DbConnection.ExecuteQuery(query, parameters);
```

**Incorrect Usage** (DO NOT USE):
```csharp
// UNSAFE - SQL injection vulnerability
string query = "SELECT * FROM Users WHERE Username = '" + username + "'";
DataTable dt = DbConnection.ExecuteQuery(query);
```

---

## Complete Examples

### Example 1: Register User

```csharp
public void RegisterUser(string username, string password, string role)
{
    // Check if username exists
    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
    SqlParameter[] checkParams = { new SqlParameter("@Username", username) };
    object result = DbConnection.ExecuteScalar(checkQuery, checkParams);
    
    if ((int)result > 0)
    {
        lblError.Text = "Username already exists";
        return;
    }
    
    // Insert new user
    string insertQuery = "INSERT INTO Users (Username, Password, Role) VALUES (@Username, @Password, @Role)";
    SqlParameter[] insertParams = {
        new SqlParameter("@Username", username),
        new SqlParameter("@Password", password),
        new SqlParameter("@Role", role)
    };
    
    int rowsAffected = DbConnection.ExecuteNonQuery(insertQuery, insertParams);
    if (rowsAffected > 0)
    {
        Response.Redirect("~/Login.aspx");
    }
}
```

### Example 2: Display Posts with Search

```csharp
public void LoadPosts(string searchTerm = "")
{
    string query = @"
        SELECT p.PostId, p.Title, p.Likes, u.Username
        FROM Posts p
        JOIN Users u ON p.UserId = u.UserId
        WHERE 1=1";
    
    SqlParameter[] parameters = null;
    
    if (!string.IsNullOrEmpty(searchTerm))
    {
        query += " AND p.Title LIKE @Search";
        parameters = new SqlParameter[] { new SqlParameter("@Search", "%" + searchTerm + "%") };
    }
    
    query += " ORDER BY p.Likes DESC";
    
    DataTable dt = DbConnection.ExecuteQuery(query, parameters);
    rptPosts.DataSource = dt;
    rptPosts.DataBind();
}
```

### Example 3: Update Like Count

```csharp
public void LikePost(int postId)
{
    string query = "UPDATE Posts SET Likes = Likes + 1 WHERE PostId = @PostId";
    SqlParameter[] parameters = { new SqlParameter("@PostId", postId) };
    
    try
    {
        DbConnection.ExecuteNonQuery(query, parameters);
        lblSuccess.Text = "Post liked!";
    }
    catch (Exception ex)
    {
        lblError.Text = "Error: " + ex.Message;
    }
}
```

### Example 4: Delete with Cascading

```csharp
public void DeletePost(int postId)
{
    try
    {
        // Delete comments first (foreign key constraint)
        string delCommentsQuery = "DELETE FROM Comments WHERE PostId = @PostId";
        SqlParameter[] params1 = { new SqlParameter("@PostId", postId) };
        DbConnection.ExecuteNonQuery(delCommentsQuery, params1);
        
        // Delete bookmarks
        string delBookmarksQuery = "DELETE FROM Bookmarks WHERE PostId = @PostId";
        DbConnection.ExecuteNonQuery(delBookmarksQuery, params1);
        
        // Delete post
        string delPostQuery = "DELETE FROM Posts WHERE PostId = @PostId";
        DbConnection.ExecuteNonQuery(delPostQuery, params1);
        
        lblSuccess.Text = "Post deleted successfully";
    }
    catch (Exception ex)
    {
        lblError.Text = "Error: " + ex.Message;
    }
}
```

---

## Error Handling

All methods wrap exceptions and throw with descriptive messages:

```csharp
try
{
    DataTable dt = DbConnection.ExecuteQuery(query, parameters);
}
catch (Exception ex)
{
    // Error contains descriptive message like "Database Query Error: ..."
    lblError.Text = ex.Message;
}
```

---

## Best Practices

1. **Always use SqlParameter for user input**
   ```csharp
   // Good
   SqlParameter[] p = { new SqlParameter("@Id", id) };
   
   // Bad
   string query = "... WHERE Id = " + id;
   ```

2. **Dispose connections properly**
   ```csharp
   // GetConnection() uses 'using' internally, so just call it
   DataTable dt = DbConnection.ExecuteQuery(query, parameters);
   ```

3. **Check for null results**
   ```csharp
   object result = DbConnection.ExecuteScalar(query, parameters);
   if (result != null)
   {
       int value = (int)result;
   }
   ```

4. **Validate rows affected**
   ```csharp
   int rowsAffected = DbConnection.ExecuteNonQuery(query, parameters);
   if (rowsAffected > 0)
   {
       // Success
   }
   ```

5. **Use meaningful parameter names**
   ```csharp
   // Good - clear what parameter represents
   new SqlParameter("@UserId", userId)
   
   // Bad - unclear
   new SqlParameter("@p1", value)
   ```

---

## Performance Tips

1. **Reuse parameter arrays**
   ```csharp
   SqlParameter[] parameters = new SqlParameter[] {
       new SqlParameter("@UserId", userId),
       new SqlParameter("@PostId", postId)
   };
   DbConnection.ExecuteQuery(query1, parameters);
   DbConnection.ExecuteQuery(query2, parameters);
   ```

2. **Use ExecuteScalar for counts**
   ```csharp
   // Fast - returns only count
   object count = DbConnection.ExecuteScalar("SELECT COUNT(*) FROM Posts");
   
   // Slower - returns full DataTable
   DataTable dt = DbConnection.ExecuteQuery("SELECT * FROM Posts");
   ```

3. **Limit columns in SELECT**
   ```csharp
   // Good - only needed columns
   string query = "SELECT UserId, Username FROM Users WHERE ...";
   
   // Bad - unnecessary data
   string query = "SELECT * FROM Users WHERE ...";
   ```

---

## Quick Reference

| Method | Use For | Returns |
|--------|---------|---------|
| GetConnection() | Direct connection access | SqlConnection |
| ExecuteQuery() | SELECT queries | DataTable |
| ExecuteNonQuery() | INSERT/UPDATE/DELETE | int (rows affected) |
| ExecuteScalar() | Single value queries | object |

---

## Common SQL Parameter Types

```csharp
new SqlParameter("@IntValue", 123);                    // int
new SqlParameter("@StringValue", "text");              // string
new SqlParameter("@DateValue", DateTime.Now);          // DateTime
new SqlParameter("@BoolValue", true);                  // bool
new SqlParameter("@NullValue", DBNull.Value);          // NULL
new SqlParameter("@SearchValue", "%" + term + "%");    // LIKE pattern
```

---

**Version**: 1.0  
**Last Updated**: 2024  
**Framework**: .NET Framework 4.7.2  
**Database**: SQL Server
