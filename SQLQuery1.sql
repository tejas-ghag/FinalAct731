CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100),
    Role NVARCHAR(50) DEFAULT 'User',
    CreatedAt DATETIME DEFAULT GETDATE()
);

CREATE TABLE Subjects (
    SubjectId INT PRIMARY KEY IDENTITY(1,1),
    SubjectName NVARCHAR(100) NOT NULL
);

CREATE TABLE Posts (
    PostId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    SubjectId INT NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX),
    ImagePath NVARCHAR(500),
    Likes INT DEFAULT 0,
    Dislikes INT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (SubjectId) REFERENCES Subjects(SubjectId)
);

CREATE TABLE Comments (
    CommentId INT PRIMARY KEY IDENTITY(1,1),
    PostId INT NOT NULL,
    UserId INT NOT NULL,
    CommentText NVARCHAR(MAX),
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (PostId) REFERENCES Posts(PostId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

CREATE TABLE PostVotes (
    VoteId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    PostId INT NOT NULL,
    VoteType NVARCHAR(10),
    UNIQUE(UserId, PostId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (PostId) REFERENCES Posts(PostId)
);

CREATE TABLE Bookmarks (
    BookmarkId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    PostId INT NOT NULL,
    UNIQUE(UserId, PostId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (PostId) REFERENCES Posts(PostId)
);

-- Insert sample data
INSERT INTO Users (Username, Password, Email, Role) VALUES 
('testuser', 'password123', 'test@example.com', 'User'),
('admin', 'admin123', 'admin@example.com', 'Admin');

INSERT INTO Subjects (SubjectName) VALUES 
('C#'),
('ASP.NET'),
('SQL Server'),
('Web Development');