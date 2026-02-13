# AskDoubt - Visual Guide & Page Flow

## 🎯 User Navigation Flow

```
┌─────────────────────────────────────────────────────────────┐
│                    NOT LOGGED IN USER                       │
├─────────────────────────────────────────────────────────────┤
│                                                               │
│  Home (View Posts) ──────┐                                   │
│                          │                                   │
│       Register ──── Create Account                           │
│         │                                                    │
│         └──────────────┐                                     │
│                        │                                     │
│       Login ──────── Validate Credentials                    │
│         │                                                    │
│         └──────────────┐                                     │
│                        │                                     │
│                  Go to Home (Logged In)                      │
│                                                               │
└─────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────┐
│                   LOGGED IN USER                             │
├─────────────────────────────────────────────────────────────┤
│                                                               │
│  ┌──────────────────────────────────────────────────┐       │
│  │              MAIN NAVIGATION                      │       │
│  ├──────────────────────────────────────────────────┤       │
│  │ Home │ Create Post │ My Doubts │ Bookmarks       │       │
│  │      │ Welcome,User │ Logout                     │       │
│  └──────────────────────────────────────────────────┘       │
│                        │                                     │
│         ┌──────────────┼──────────────┐                      │
│         │              │              │                      │
│         ▼              ▼              ▼                      │
│    [Home]       [Create Post]   [My Doubts]                 │
│     Page              Page           Page                    │
│         │              │              │                      │
│         │ Like/        │ Submit       │ Delete               │
│         │ Dislike      │ Post         │ Post                 │
│         │ Search       │ Upload       │                      │
│         │ Bookmark     │ Image        │                      │
│         │              │              │                      │
│         └──────────────┼──────────────┘                      │
│                        │                                     │
│                  [Post Details]                             │
│                      Page                                   │
│                        │                                     │
│         ┌──────────────┼──────────────┐                      │
│         │              │              │                      │
│         ▼              ▼              ▼                      │
│    View Post    Add Comment    Like/Dislike                │
│    Full Text    Like/Dislike   Comments                     │
│    and          Comments                                    │
│    Comments                                                 │
│                                                               │
│  ┌────────────────────────────────────────┐                 │
│  │    Welcome, User ──── [Profile]        │                 │
│  ├────────────────────────────────────────┤                 │
│  │ View Info │ Change Password │ Delete   │                 │
│  │           │ Account                    │                 │
│  └────────────────────────────────────────┘                 │
│                                                               │
│  [Logout] ──── Session Cleared ──── Redirect Home            │
│                                                               │
└─────────────────────────────────────────────────────────────┘
```

---

## 📄 Page Details

### 1. HOME PAGE (Home.aspx)
```
┌─────────────────────────────────────────────┐
│  AskDoubt (Navigation Bar)                  │
├─────────────────────────────────────────────┤
│                                               │
│  Search: [____________] [Search] [Reset]    │
│                                               │
│  ┌─────────────────────────────────────┐   │
│  │ Post Title                          │   │
│  │ Subject: CS | By: john | 2 days ago │   │
│  │                                     │   │
│  │ Post description text...            │   │
│  │                                     │   │
│  │ [View Comments] [👍 5] [👎 2]        │   │
│  │ [🔖 Bookmark]                       │   │
│  └─────────────────────────────────────┘   │
│                                               │
│  ┌─────────────────────────────────────┐   │
│  │ Another Post Title                  │   │
│  │ ...                                 │   │
│  └─────────────────────────────────────┘   │
│                                               │
└─────────────────────────────────────────────┘
```

### 2. REGISTER PAGE (Register.aspx)
```
┌─────────────────────────────────────┐
│  Register                             │
├─────────────────────────────────────┤
│                                       │
│  Username: [___________]              │
│  Password: [___________]              │
│                                       │
│  Role: [Select Role      ▼]           │
│         [Peer]                        │
│         [Jr]                          │
│         [Sr]                          │
│         [Alumni]                      │
│                                       │
│  [Register] [Already? Login]          │
│                                       │
│  Error message if any                 │
│                                       │
└─────────────────────────────────────┘
```

### 3. LOGIN PAGE (Login.aspx)
```
┌─────────────────────────────────────┐
│  Login                                │
├─────────────────────────────────────┤
│                                       │
│  Username: [___________]              │
│  Password: [___________]              │
│                                       │
│  [Login] [Don't have? Register]       │
│                                       │
│  Error message if any                 │
│                                       │
└─────────────────────────────────────┘
```

### 4. CREATE POST PAGE (CreatePost.aspx)
```
┌──────────────────────────────────────┐
│  Create Post                          │
├──────────────────────────────────────┤
│                                        │
│  Subject: [Select Subject    ▼]       │
│           [Mathematics]               │
│           [Physics]                   │
│           [Computer Science]          │
│           ...                         │
│                                        │
│  Title: [_________________]           │
│                                        │
│  Description:                         │
│  [_______________________]            │
│  [_______________________]            │
│  [_______________________]            │
│                                        │
│  Image (Optional): [Choose File]      │
│                                        │
│  [Create Post] [Cancel]               │
│                                        │
│  Error message if any                 │
│                                        │
└──────────────────────────────────────┘
```

### 5. POST DETAILS PAGE (PostDetails.aspx)
```
┌──────────────────────────────────────┐
│  Post Title                            │
│  Subject: CS | By: john | 2 days ago  │
├──────────────────────────────────────┤
│                                        │
│  [Image if exists]                    │
│                                        │
│  Full post description...              │
│                                        │
│  [👍 Like (5)] [👎 Dislike (2)]        │
│                                        │
├──────────────────────────────────────┤
│  COMMENTS                              │
├──────────────────────────────────────┤
│                                        │
│  jane - 1 day ago                     │
│  Great question! Here's the answer... │
│  [👍 Like (1)] [👎 Dislike (0)]       │
│                                        │
│  john_reply - 12 hours ago            │
│  Thanks for the answer!                │
│  [👍 Like (0)] [👎 Dislike (0)]       │
│                                        │
├──────────────────────────────────────┤
│  ADD COMMENT                           │
│  [_______________________]            │
│  [_______________________]            │
│  [Post Comment]                       │
│                                        │
└──────────────────────────────────────┘
```

### 6. MY DOUBTS PAGE (MyDoubts.aspx)
```
┌──────────────────────────────────────┐
│  My Doubts (Posts)                    │
├──────────────────────────────────────┤
│                                        │
│  ┌────────────────────────────────┐  │
│  │ My First Question               │  │
│  │ CS | 5 days ago                 │  │
│  │ Likes: 3 | Dislikes: 1          │  │
│  │ [View Details] [Delete]         │  │
│  └────────────────────────────────┘  │
│                                        │
│  ┌────────────────────────────────┐  │
│  │ Another Post                    │  │
│  │ ...                             │  │
│  └────────────────────────────────┘  │
│                                        │
│  No posts yet.                         │
│                                        │
└──────────────────────────────────────┘
```

### 7. BOOKMARKS PAGE (Bookmark.aspx)
```
┌──────────────────────────────────────┐
│  My Bookmarks                         │
├──────────────────────────────────────┤
│                                        │
│  ┌────────────────────────────────┐  │
│  │ Bookmarked Post Title            │  │
│  │ Subject: Math | By: prof | Now  │  │
│  │ Description preview...            │  │
│  │ Likes: 10 | Dislikes: 0          │  │
│  │ [View Details] [Remove]         │  │
│  └────────────────────────────────┘  │
│                                        │
│  ┌────────────────────────────────┐  │
│  │ Another Bookmarked Post         │  │
│  │ ...                             │  │
│  └────────────────────────────────┘  │
│                                        │
│  No bookmarks yet.                     │
│                                        │
└──────────────────────────────────────┘
```

### 8. PROFILE PAGE (Profile.aspx)
```
┌──────────────────────────────────────┐
│  My Profile                            │
├──────────────────────────────────────┤
│                                        │
│  Username: john                       │
│  Role: Peer                            │
│  Member Since: 2024-01-15 10:30       │
│                                        │
├──────────────────────────────────────┤
│  CHANGE PASSWORD                       │
│                                        │
│  New Password: [___________]          │
│  [Update Password]                    │
│                                        │
├──────────────────────────────────────┤
│  DANGER ZONE                           │
│                                        │
│  [Delete Account]                     │
│  (Permanently delete account & data)  │
│                                        │
│  Success/Error message                 │
│                                        │
└──────────────────────────────────────┘
```

---

## 🔄 Database Relations Diagram

```
┌──────────────┐
│    Users     │
├──────────────┤
│ UserId (PK)  │◄─────────┐
│ Username     │          │
│ Password     │          │
│ Role         │          │
│ CreatedAt    │          │
└──────────────┘          │
        ▲                 │
        │                 │
        │           ┌─────┴────────┐
        │           │              │
        │      ┌────────────┐  ┌───────────┐
        │      │  Posts     │  │ Comments  │
        │      ├────────────┤  ├───────────┤
        │      │ PostId(PK) │  │CommentId()│
        └──────┤ UserId(FK) │  │ PostId(FK)│
        │      │ SubjectId()│  │ UserId(FK)│
        │      │ Title      │  │CommentText│
        │      │Description │  │ Likes     │
        │      │ImagePath   │  │Dislikes   │
        │      │ Likes      │  │CreatedAt  │
        │      │Dislikes    │  └───────────┘
        │      │CreatedAt   │
        │      └────────────┘
        │           ▲
        │           │
    ┌───┴─────────┐ │
    │  Bookmarks  │ │
    ├─────────────┤ │
    │BookmarkId   │ │
    │ UserId(FK)──┼─┘
    │ PostId(FK)──┘
    │ CreatedAt   │
    └─────────────┘

        ┌──────────┐
        │ Subjects │
        ├──────────┤
        │SubjectId │◄──────┐
        │SubjectName       │
        └──────────┘       │
                   ┌─────────────┘
                   │
              (Posts.SubjectId)
```

---

## 🎨 Color & Status Reference

### User Status Indicators
```
✅ Logged In
   - Full navigation
   - Can create posts
   - Can comment
   - Can bookmark
   - Can like/dislike

❌ Not Logged In
   - Limited navigation
   - Can view posts only
   - Cannot interact
   - Redirect to login
```

### Post Status
```
👍 Liked by current user - show like count
👎 Disliked by current user - show dislike count
🔖 Bookmarked by current user - show bookmark option
📅 Shows creation date/time
👤 Shows original author
```

---

## 🔐 Session State Machine

```
START
  │
  ├─► Not Authenticated
  │   ├─► Register.aspx ──► Create User ──┐
  │   └─► Login.aspx ──────────────────────┤
  │                                         │
  └─────────────────────────────────────────┤
                                             │
                                             ▼
                            Authenticated (Session Created)
                                             │
                       ┌─────────────────────┼─────────────────┐
                       │                     │                 │
                       ▼                     ▼                 ▼
                  [Home.aspx]         [CreatePost.aspx]   [Profile.aspx]
                   [MyDoubts]           [PostDetails]     [Bookmark.aspx]
                                                               │
                                             ┌─────────────────┘
                                             │
                                             ▼
                                        [Logout]
                                             │
                                             ▼
                                  Session Cleared
                                             │
                                             ▼
                                       Home.aspx (Not Authenticated)
```

---

## 📊 Data Flow Examples

### Example 1: Create & View Post
```
1. User clicks [Create Post]
   └─► CreatePost.aspx loads
       ├─► Dropdown populated from Subjects table
       └─► Awaiting user input

2. User fills form and clicks [Create Post]
   └─► CreatePost.aspx.cs btnCreate_Click()
       ├─► Validate inputs
       ├─► Handle image upload
       └─► INSERT into Posts table
           └─► DbConnection.ExecuteNonQuery()
               └─► Redirect to Home.aspx

3. Home.aspx loads
   └─► Home.aspx.cs LoadPosts()
       ├─► SELECT from Posts JOIN Subjects JOIN Users
       └─► DbConnection.ExecuteQuery()
           └─► Bind to Repeater
               └─► Display all posts including new one
```

### Example 2: Like & Comment Flow
```
1. User clicks [Like] on post
   └─► Home.aspx.cs LikeDislike_Command()
       ├─► Check Session["UserId"]
       ├─► UPDATE Posts SET Likes = Likes + 1
       └─► DbConnection.ExecuteNonQuery()
           └─► Reload posts
               └─► Display updated like count

2. User clicks [View Comments]
   └─► PostDetails.aspx?PostId=123
       └─► PostDetails.aspx.cs Page_Load()
           ├─► SELECT post details
           ├─► SELECT comments for post
           └─► DbConnection.ExecuteQuery() (called twice)
               └─► Display post and comments

3. User types comment and clicks [Post Comment]
   └─► PostDetails.aspx.cs btnAddComment_Click()
       ├─► Check Session["UserId"]
       ├─► INSERT into Comments table
       ├─► DbConnection.ExecuteNonQuery()
       └─► Reload comments
           └─► Display new comment
```

---

## ⚡ Performance Considerations

```
Slow Operations:
├─► SELECT * (use specific columns)
├─► No WHERE clause (filter data)
└─► Multiple separate queries (use JOIN)

Optimized:
├─► SELECT specific columns
├─► Use WHERE to filter
└─► Use JOIN for related tables
```

---

## 🎯 Key Takeaways

1. **Session Management**: Always check `Session["UserId"]` before protected actions
2. **Error Handling**: Wrap DB calls in try-catch
3. **Parameterized Queries**: Always use `@parameters` for user input
4. **Cascading Deletes**: Delete related records first (Comments, then Posts)
5. **Search Functionality**: Use LIKE with wildcards: `"%" + term + "%"`

---

This visual guide helps understand the complete flow and structure of the AskDoubt application.
