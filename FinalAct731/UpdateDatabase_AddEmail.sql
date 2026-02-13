-- Script to update Users table to support email login
-- Run this in Server Explorer after backup

-- Add UNIQUE constraint to Email if not already done
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'UQ_Users_Email' AND object_id = OBJECT_ID('Users'))
BEGIN
    ALTER TABLE Users ADD CONSTRAINT UQ_Users_Email UNIQUE (Email);
END

-- Optional: Add email to existing users if Email column is NULL
-- UPDATE Users SET Email = Username + '@example.com' WHERE Email IS NULL;

PRINT 'Database schema updated successfully';
