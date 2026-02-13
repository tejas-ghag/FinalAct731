-- ========================================
-- FIX DATABASE ROLES CONSTRAINT
-- ========================================
-- Run this in SQL Server Management Studio
-- ========================================

USE master;
GO

-- Step 1: Drop the old database
IF EXISTS(SELECT * FROM sys.databases WHERE name = 'AskDoubtDB')
BEGIN
    ALTER DATABASE AskDoubtDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE AskDoubtDB;
END
GO

-- Step 2: Create new database
CREATE DATABASE AskDoubtDB;
GO

USE AskDoubtDB;
GO

-- Step 3: Create Users Table with NEW roles (FY, SY, TY, Alumni)
CREATE TABLE Users (
    UserId INT PRIMARY KEY IDENTITY(1,1),
    Username NVARCHAR(100) UNIQUE NOT NULL,
    Password NVARCHAR(255) NOT NULL,
    Role NVARCHAR(50) NOT NULL CHECK (Role IN ('FY', 'SY', 'TY', 'Alumni')),
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- Step 4: Create Subjects Table
CREATE TABLE Subjects (
    SubjectId INT PRIMARY KEY IDENTITY(1,1),
    SubjectName NVARCHAR(100) NOT NULL UNIQUE
);

-- Step 5: Create Posts Table
CREATE TABLE Posts (
    PostId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    SubjectId INT NOT NULL,
    Title NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX) NOT NULL,
    ImagePath NVARCHAR(500),
    Likes INT DEFAULT 0,
    Dislikes INT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (SubjectId) REFERENCES Subjects(SubjectId)
);

-- Step 6: Create Comments Table
CREATE TABLE Comments (
    CommentId INT PRIMARY KEY IDENTITY(1,1),
    PostId INT NOT NULL,
    UserId INT NOT NULL,
    CommentText NVARCHAR(MAX) NOT NULL,
    Likes INT DEFAULT 0,
    Dislikes INT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (PostId) REFERENCES Posts(PostId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId)
);

-- Step 7: Create Bookmarks Table
CREATE TABLE Bookmarks (
    BookmarkId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    PostId INT NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (PostId) REFERENCES Posts(PostId),
    UNIQUE(UserId, PostId)
);

-- Step 8: Create PostVotes Table - Track user votes on posts
CREATE TABLE PostVotes (
    VoteId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    PostId INT NOT NULL,
    VoteType NVARCHAR(10) NOT NULL CHECK (VoteType IN ('Like', 'Dislike')),
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (PostId) REFERENCES Posts(PostId),
    UNIQUE(UserId, PostId)
);

-- Step 9: Create CommentVotes Table - Track user votes on comments
CREATE TABLE CommentVotes (
    VoteId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    CommentId INT NOT NULL,
    VoteType NVARCHAR(10) NOT NULL CHECK (VoteType IN ('Like', 'Dislike')),
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserId) REFERENCES Users(UserId),
    FOREIGN KEY (CommentId) REFERENCES Comments(CommentId),
    UNIQUE(UserId, CommentId)
);

-- Step 10: Insert Sample Subjects
INSERT INTO Subjects (SubjectName) VALUES
('Mathematics'),
('C++'),
('C#'),
('Python'),
('Computer Network'),
('Statistics'),
('Java');

GO

-- Done!
PRINT 'Database recreated successfully with new roles: FY, SY, TY, Alumni'
GO
