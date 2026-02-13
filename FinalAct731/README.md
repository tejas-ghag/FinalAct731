# AskDoubt - ASP.NET Web Forms Project

A complete ASP.NET Web Forms project for a Q&A and doubt-sharing platform built with .NET Framework 4.7.2.

## Project Structure

```
FinalAct731/
├── App_Start/                 # Application startup configuration
├── Scripts/                   # JavaScript files (Bootstrap, jQuery)
├── Content/                   # CSS stylesheets
├── Uploads/                   # User-uploaded images
│
├── Site.Master               # Master page (main layout)
├── Site.Master.cs            # Master page code-behind
├── Site.Master.designer.cs   # Master page designer
│
├── Database_Setup.sql        # SQL database creation script
├── DbConnection.cs           # Database connection utility class
├── Web.config                # Configuration file with connection string
│
├── Register.aspx             # User registration page
├── Register.aspx.cs
├── Register.aspx.designer.cs
│
├── Login.aspx                # User login page
├── Login.aspx.cs
├── Login.aspx.designer.cs
│
├── Home.aspx                 # Home page - display all posts
├── Home.aspx.cs
├── Home.aspx.designer.cs
│
├── CreatePost.aspx           # Create new post/doubt
├── CreatePost.aspx.cs
├── CreatePost.aspx.designer.cs
│
├── PostDetails.aspx          # View single post with comments
├── PostDetails.aspx.cs
├── PostDetails.aspx.designer.cs
│
├── MyDoubts.aspx             # Show user's own posts
├── MyDoubts.aspx.cs
├── MyDoubts.aspx.designer.cs
│
├── Bookmark.aspx             # Show bookmarked posts
├── Bookmark.aspx.cs
├── Bookmark.aspx.designer.cs
│
├── Profile.aspx              # User profile page
├── Profile.aspx.cs
├── Profile.aspx.designer.cs
│
└── README.md                 # This file
```

## Database Setup

### 1. Create Database

Run the `Database_Setup.sql` script in SQL Server Management Studio:

```sql
-- Opens in SSMS and execute the full script
-- Creates AskDoubtDB database with all required tables
```

### 2. Database Tables

- **Users**: Stores user accounts (UserId, Username, Password, Role, CreatedAt)
- **Subjects**: Subject categories (SubjectId, SubjectName)
- **Posts**: User posts/doubts (PostId, UserId, SubjectId, Title, Description, ImagePath, Likes, Dislikes, CreatedAt)
- **Comments**: Comments on posts (CommentId, PostId, UserId, CommentText, Likes, Dislikes, CreatedAt)
- **Bookmarks**: Bookmarked posts (BookmarkId, UserId, PostId, CreatedAt)

### 3. User Roles

- **Peer** - Regular user
- **Jr** - Junior member
- **Sr** - Senior member
- **Alumni** - Alumni member

## Features

### Authentication
- User registration with role selection
- Login with session management
- Secure password storage (stored as-is, consider hashing in production)
- Logout with session cleanup

### Posts Management
- Create new posts with subject, title, description, and optional image
- View all posts sorted by likes (descending)
- Search posts by title or subject
- Like/Dislike posts
- View post comments

### Comments
- Add comments to posts
- Like/Dislike comments
- Comments display with username and timestamp

### Bookmarks
- Bookmark posts for later viewing
- Remove bookmarks
- Dedicated bookmarks page

### User Profile
- View profile information
- Change password
- Delete account (with cascading deletion of user data)

### Navigation
- Responsive master page navigation
- Different menu items based on login status
- Quick access to all major features

## How to Run

### Prerequisites
- Visual Studio 2019 or later
- SQL Server (local or remote)
- .NET Framework 4.7.2

### Setup Steps

1. **Open Project**
   - Open `FinalAct731.csproj` in Visual Studio

2. **Update Connection String**
   - Edit `Web.config`
   - Update `AskDoubtCS` connection string if needed
   ```xml
   <add name="AskDoubtCS" connectionString="Server=.;Database=AskDoubtDB;Integrated Security=true;" />
   ```

3. **Create Database**
   - Open SQL Server Management Studio
   - Execute `Database_Setup.sql`
   - This creates the database and inserts sample subjects

4. **Build Solution**
   - Press `Ctrl+Shift+B` to build
   - Ensure no compilation errors

5. **Run Application**
   - Press `F5` to start debugging
   - Application opens in browser at `http://localhost/FinalAct731/`

## Usage Workflow

### 1. Register New User
- Navigate to `/Register.aspx`
- Enter username and password
- Select role
- System checks for duplicate usernames

### 2. Login
- Navigate to `/Login.aspx`
- Enter credentials
- Session variables set: `UserId`, `Username`, `Role`
- Redirects to Home page

### 3. Create Post
- Click "Create Post" in navigation
- Select subject from dropdown
- Enter title and description
- Optionally upload image
- Post is inserted into database

### 4. Browse Posts
- Home page displays all posts
- Sorted by likes (highest first)
- Search by title or subject
- Like/Dislike posts
- Click "View Comments" to see details

### 5. View Post Details
- View full post content
- See all comments
- Add new comments (if logged in)
- Like/Dislike individual comments

### 6. Manage Bookmarks
- Click "Bookmark" button on any post
- View all bookmarks in `/Bookmark.aspx`
- Remove bookmarks as needed

### 7. View My Doubts
- Click "My Doubts" to see your posts
- Delete your own posts
- Posts can be deleted individually

### 8. Profile Management
- Click "Welcome, [Username]" in navigation
- View profile information
- Change password
- Delete account (irreversible)

## Key Classes & Methods

### DbConnection.cs
- `ExecuteQuery()` - Returns DataTable from SELECT query
- `ExecuteNonQuery()` - Executes INSERT, UPDATE, DELETE
- `ExecuteScalar()` - Returns single value (count, id, etc.)

All methods accept parameterized SQL and SqlParameters for security.

### Navigation (Site.Master.cs)
- Dynamically shows/hides menu items based on session
- Displays logged-in username
- Handles logout

### Authentication Flow
- `Session["UserId"]` - Stores user ID
- `Session["Username"]` - Stores username
- `Session["Role"]` - Stores user role

Pages check `if (Session["UserId"] == null)` before allowing protected actions.

## Parameterized Queries

All database operations use parameterized queries to prevent SQL injection:

```csharp
// Example:
string query = "SELECT * FROM Posts WHERE Title LIKE @Search";
SqlParameter[] parameters = { new SqlParameter("@Search", "%" + search + "%") };
DataTable dt = DbConnection.ExecuteQuery(query, parameters);
```

## Security Considerations

### Current Implementation
- Uses Session for authentication (server-side)
- Parameterized queries prevent SQL injection
- Checks session before protected operations

### Production Improvements Needed
- Hash passwords (bcrypt, PBKDF2, or Argon2)
- Implement HTTPS
- Add CSRF tokens
- Use Stored Procedures instead of dynamic SQL
- Implement rate limiting
- Add input validation (regex for usernames, email validation, etc.)
- Use ASP.NET Identity for better authentication
- Implement role-based access control (RBAC) more robustly

## File Upload

- Images uploaded to `/Uploads/` folder
- Filenames randomized to prevent conflicts
- Image path stored in Posts table
- Images displayed on post details page

## Notes for Exam/Viva

1. **Architecture**: Clean separation of UI (ASPX), code-behind (CS), and data access (DbConnection)

2. **Database**: Normalized schema with proper relationships and constraints

3. **Security**: Uses parameterized queries throughout - no string concatenation in SQL

4. **Session Management**: Proper session validation on protected pages

5. **Error Handling**: Try-catch blocks with user-friendly messages

6. **Code Quality**: Comments where needed, meaningful variable names, consistent formatting

## Common Issues & Solutions

### Issue: "DbConnection does not exist"
- **Solution**: Ensure `DbConnection.cs` is in the project root, not in `App_Code`

### Issue: Connection string error
- **Solution**: Check SQL Server is running, verify `AskDoubtCS` in `Web.config`, check database name is correct

### Issue: Image upload fails
- **Solution**: Ensure `/Uploads/` folder exists and IIS/Visual Studio has write permissions

### Issue: Session expires
- **Solution**: Normal behavior - user must login again. To extend, modify `<sessionState>` in `Web.config`

## Testing

### Test Cases
1. Register new user and verify username is unique
2. Login with valid/invalid credentials
3. Create post and verify it appears on home page
4. Like post and verify count increases
5. Bookmark post and remove bookmark
6. Add comment and verify it appears
7. Search posts and verify filtering works
8. Delete post and verify comments/bookmarks are also deleted
9. Delete account and verify all user data is removed
10. Logout and verify session is cleared

## Browser Compatibility

- Chrome/Edge (latest)
- Firefox (latest)
- Safari (latest)
- Requires JavaScript enabled for navigation (Bootstrap)

## Performance Considerations

- Posts are sorted by Likes DESC for better UX
- Consider adding pagination for large post lists
- Database indexes on foreign keys and frequently searched columns
- Cache subjects dropdown to reduce DB queries

## Future Enhancements

1. Pagination for posts and comments
2. User reputation/points system
3. Tags for posts
4. Advanced search filters
5. Notifications system
6. Direct messaging between users
7. Admin dashboard
8. Spam/moderation tools
9. Rich text editor for posts
10. Post editing/deletion by author

---

**Project Type**: ASP.NET Web Forms (.NET Framework 4.7.2)  
**Database**: SQL Server  
**UI Framework**: Bootstrap 5  
**Created**: 2024
