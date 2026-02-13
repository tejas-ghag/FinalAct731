# 🎯 AskDoubt - Quick Reference Card

## ⚡ Quick Facts

| Item | Details |
|------|---------|
| **Type** | ASP.NET Web Forms Application |
| **Framework** | .NET 4.7.2 |
| **Database** | SQL Server (AskDoubtDB) |
| **Build Status** | ✅ Successful |
| **Pages** | 8 main pages |
| **Tables** | 5 (Users, Subjects, Posts, Comments, Bookmarks) |
| **Security** | Parameterized queries, Session validation |
| **UI Framework** | Bootstrap 5 |

---

## 🗂️ Main Pages

```
Register.aspx       ← User signup
Login.aspx          ← User login
Home.aspx           ← View all posts
CreatePost.aspx     ← Create new post
PostDetails.aspx    ← View post + comments
MyDoubts.aspx       ← User's posts
Bookmark.aspx       ← Saved posts
Profile.aspx        ← User profile
```

---

## 📚 Documentation Quick Links

| File | Purpose | Read Time |
|------|---------|-----------|
| **START_HERE.md** | Quick overview | 2 min |
| **SETUP_GUIDE.md** | Setup instructions | 10 min |
| **README.md** | Full documentation | 20 min |
| **VISUAL_GUIDE.md** | Diagrams & flows | 15 min |
| **DbConnection_Reference.md** | Database API | 10 min |
| **PROJECT_SUMMARY.md** | Project overview | 5 min |

---

## 🚀 Setup in 5 Steps

```
1. Run Database_Setup.sql in SQL Server
2. Verify connection string in Web.config
3. Press Ctrl+Shift+B to build
4. Press F5 to run
5. Test in browser
```

---

## 📋 Database Tables

### Users
```sql
UserId (PK), Username (UNIQUE), Password, Role, CreatedAt
```

### Subjects
```sql
SubjectId (PK), SubjectName (UNIQUE)
```

### Posts
```sql
PostId (PK), UserId (FK), SubjectId (FK), Title, Description, 
ImagePath, Likes, Dislikes, CreatedAt
```

### Comments
```sql
CommentId (PK), PostId (FK), UserId (FK), CommentText, 
Likes, Dislikes, CreatedAt
```

### Bookmarks
```sql
BookmarkId (PK), UserId (FK), PostId (FK), CreatedAt
```

---

## 💻 DbConnection Methods

```csharp
// SELECT query
DataTable dt = DbConnection.ExecuteQuery(query, parameters);

// INSERT/UPDATE/DELETE
int rowsAffected = DbConnection.ExecuteNonQuery(query, parameters);

// COUNT, SUM, or single value
object result = DbConnection.ExecuteScalar(query, parameters);
```

---

## 🔐 Key Session Variables

```csharp
Session["UserId"]     // int - User ID
Session["Username"]   // string - Username
Session["Role"]       // string - User role
```

---

## ✨ Features

### Posts
- ✅ Create, Read, Update, Delete
- ✅ Search by title/subject
- ✅ Like/Dislike
- ✅ Image upload

### Comments
- ✅ Add, View, Delete
- ✅ Like/Dislike

### Bookmarks
- ✅ Save, View, Remove

### User
- ✅ Register, Login, Logout
- ✅ Change password
- ✅ Delete account

---

## 🛡️ Security

```
✅ Parameterized queries
✅ Session validation  
✅ Input validation
✅ Error handling
✅ Cascading deletes
```

---

## 🔧 Common Tasks

### Add New Page
```
1. Copy existing .aspx file
2. Create new .cs code-behind
3. Create .designer.cs file
4. Use DbConnection for DB operations
```

### Query Database
```csharp
// Example: Get user
string query = "SELECT * FROM Users WHERE UserId = @UserId";
SqlParameter[] parms = { new SqlParameter("@UserId", userId) };
DataTable dt = DbConnection.ExecuteQuery(query, parms);
```

### Insert Data
```csharp
string query = "INSERT INTO Posts (UserId, Title) VALUES (@UserId, @Title)";
SqlParameter[] parms = {
    new SqlParameter("@UserId", userId),
    new SqlParameter("@Title", title)
};
DbConnection.ExecuteNonQuery(query, parms);
```

---

## 🎓 File Types

| Extension | Purpose |
|-----------|---------|
| `.aspx` | UI markup (HTML + ASP.NET controls) |
| `.aspx.cs` | Code-behind (C# business logic) |
| `.aspx.designer.cs` | Auto-generated control declarations |
| `.sql` | SQL scripts |
| `.cs` | C# classes (like DbConnection) |

---

## 🚨 Troubleshooting

### Build Error: "DbConnection not found"
**Solution**: Ensure DbConnection.cs is in project root (not in App_Code)

### Database Error: "Cannot connect"
**Solution**: 
- Check SQL Server is running
- Verify connection string in Web.config
- Ensure AskDoubtDB exists

### Page Error: "Invalid operation"
**Solution**: 
- Check Session["UserId"] is set (login first)
- Check error message on page
- Review Visual Studio Output window

### Build Takes Long
**Solution**: 
- Close Visual Studio
- Delete bin and obj folders
- Reopen and rebuild

---

## 🎯 Session Flow

```
Start → Not Authenticated
         │
         ├─ Register.aspx ──→ Login.aspx
         │
         ├─ Login.aspx ──→ Validate ──→ Create Session
         │
         └─ Authenticated (Session["UserId"] set)
            │
            ├─ Home.aspx (browse posts)
            ├─ CreatePost.aspx (if logged in)
            ├─ Profile.aspx (if logged in)
            └─ [Logout] ──→ Clear Session
               │
               └─ Not Authenticated
```

---

## 📊 Data Types Reference

```csharp
new SqlParameter("@Id", 123);                // int
new SqlParameter("@Name", "John");           // string
new SqlParameter("@Date", DateTime.Now);     // DateTime
new SqlParameter("@Active", true);           // bool
new SqlParameter("@Value", DBNull.Value);    // NULL
new SqlParameter("@Search", "%term%");       // LIKE pattern
```

---

## 🎨 Bootstrap Classes Used

| Class | Usage |
|-------|-------|
| `.container` | Fixed-width wrapper |
| `.row` | Flex row |
| `.col-md-*` | Responsive columns |
| `.btn btn-primary` | Primary button |
| `.form-control` | Form input |
| `.alert` | Alert box |
| `.dropdown` | Dropdown menu |
| `.navbar` | Navigation bar |

---

## ✅ Pre-Launch Checklist

```
Database Setup
□ SQL Server running
□ Database created
□ Tables created
□ Connection string correct

Code
□ Build successful
□ No errors
□ No warnings

Testing
□ Can register
□ Can login
□ Can create post
□ Can add comment
□ Can bookmark

Documentation
□ Setup guide read
□ API reference reviewed
□ Architecture understood
```

---

## 🎯 Interview Answers

**Q: What are the 5 database tables?**
A: Users, Subjects, Posts, Comments, Bookmarks

**Q: How do you prevent SQL injection?**
A: Use parameterized queries with SqlParameter[]

**Q: How is authentication handled?**
A: Session-based - Session["UserId"] stores logged-in user

**Q: What's the architecture?**
A: Three-tier - UI (ASPX), Business Logic (CS), Data Access (DbConnection)

**Q: How do you cascade deletes?**
A: Delete related records in order (Comments, then Posts, etc.)

---

## 📝 Common SQL Snippets

```sql
-- Count posts
SELECT COUNT(*) FROM Posts

-- Get user's posts
SELECT * FROM Posts WHERE UserId = @UserId

-- Get post with details
SELECT p.*, s.SubjectName, u.Username 
FROM Posts p
JOIN Subjects s ON p.SubjectId = s.SubjectId
JOIN Users u ON p.UserId = u.UserId
WHERE p.PostId = @PostId

-- Increment likes
UPDATE Posts SET Likes = Likes + 1 WHERE PostId = @PostId

-- Delete post with comments
DELETE FROM Comments WHERE PostId = @PostId
DELETE FROM Bookmarks WHERE PostId = @PostId
DELETE FROM Posts WHERE PostId = @PostId
```

---

## 🚀 Deployment Checklist

```
Before Production:
□ Hash passwords (don't store plain text)
□ Enable HTTPS
□ Set up CSRF protection
□ Add rate limiting
□ Enable logging
□ Set up backups
□ Configure monitoring
□ Use secrets vault
□ Run security scan
□ Load test application
```

---

## 📞 Where to Find Things

| I need... | Look in... |
|-----------|-----------|
| Setup help | SETUP_GUIDE.md |
| Full guide | README.md |
| Diagrams | VISUAL_GUIDE.md |
| API docs | DbConnection_Reference.md |
| Project status | PROJECT_SUMMARY.md |
| Navigation | INDEX.md |
| Quick start | START_HERE.md |
| This card | QUICK_REFERENCE.md |

---

## ⏱️ Time Estimates

| Task | Time |
|------|------|
| Setup (first time) | 15 min |
| Build | 1-2 min |
| First test | 5 min |
| Read documentation | 30 min |
| Understand codebase | 1-2 hours |
| Make changes | 5-10 min per change |
| Deploy | 30 min |

---

## 🎓 Exam Prep Notes

**Focus on:**
- Architecture (3-tier design)
- Security (parameterized queries)
- Database (schema & relationships)
- Session management (authentication)
- Error handling (try-catch blocks)

**Be ready to explain:**
- Why parameterized queries?
- How authentication works?
- Database design decisions
- Error handling strategy
- Scalability considerations

---

**Status**: ✅ Ready  
**Build**: ✅ Successful  
**Documentation**: ✅ Complete  

🚀 **Start with**: [START_HERE.md](START_HERE.md)
