-- Creates the Users table for login and
-- 11 sample logins. Safe to run again.
-- Run StudentMarks.sql before this file.
--
-- Sample passwords (for learning only):
--   teacher       Teacher@123
--   1001 to 1010  Student@1001 to Student@1010
--
-- Only the hash is stored in the table,
-- never the password itself.

USE StudentMarksDb;
GO

IF OBJECT_ID('dbo.Users') IS NULL
CREATE TABLE dbo.Users
(
    UserId       INT IDENTITY(1,1) NOT NULL,
    UserName     NVARCHAR(50)      NOT NULL,
    PasswordHash VARCHAR(200)      NOT NULL,
    Role         VARCHAR(20)       NOT NULL,
    RollNumber   INT               NULL,

    CONSTRAINT PK_Users
        PRIMARY KEY (UserId),

    CONSTRAINT UQ_Users_UserName
        UNIQUE (UserName),

    CONSTRAINT FK_Users_Students
        FOREIGN KEY (RollNumber)
        REFERENCES dbo.Students (RollNumber),

    -- A student must have a roll number.
    -- A teacher must not have one.
    CONSTRAINT CK_Users_Role
        CHECK
        (
            (Role = 'Student'
             AND RollNumber IS NOT NULL)
            OR
            (Role = 'Teacher'
             AND RollNumber IS NULL)
        )
);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Users)
INSERT INTO dbo.Users
(
    UserName, Role, RollNumber, PasswordHash
)
VALUES
(N'teacher', 'Teacher', NULL,
 'AQAAAAIAAYagAAAAEAu5DEVcccz9kw0k2faogeTLDa'
 +'cRTWvgXRZmCIX2czaQ7/k1xDBq2ArXfDh2Xw76sw=='),

(N'1001', 'Student', 1001,
 'AQAAAAIAAYagAAAAELewpYRPd3LszsNdLR0U/TC/uv'
 +'mFeTXwsOY3HT57bX6hc2ZMiZ2KfXvUB+7BhDkdbA=='),

(N'1002', 'Student', 1002,
 'AQAAAAIAAYagAAAAEFvcELXxeFmUnwpYtHexxhK7La'
 +'zgP+oiAAsTquSFW4Y8BSDuvPAHBW+bxgK6w+a8yA=='),

(N'1003', 'Student', 1003,
 'AQAAAAIAAYagAAAAEKLv/ZPORMLn6wcC18uK5s0uwc'
 +'+y2GUCyyhZMc/x1L+ZwQTZBRA8R7SSbdGKEtM3vw=='),

(N'1004', 'Student', 1004,
 'AQAAAAIAAYagAAAAEGLLVdVIeaYkGlLH8tklZOthpC'
 +'I07Kvft5U8LCC/p2GrafW522rl8/7eBewXqxPAQg=='),

(N'1005', 'Student', 1005,
 'AQAAAAIAAYagAAAAEPbSDvKPnxzuddgiHdsQwedqC1'
 +'32TQnr5j86Gk5LIfoMEc4Xha2FXHciv98I1Lo4Ig=='),

(N'1006', 'Student', 1006,
 'AQAAAAIAAYagAAAAEAFOezwSqt79Oy/stliPCrSgu8'
 +'7PS85WZhp8jJSa6caQMFG6JFDsVq68nbsb+T1qIw=='),

(N'1007', 'Student', 1007,
 'AQAAAAIAAYagAAAAECHOvXV2L6RF+oduiciqOh5CHZ'
 +'hhLEGpWI2B9ydjVRmqVT5VLeU2yJbTFhq4Wkq+EQ=='),

(N'1008', 'Student', 1008,
 'AQAAAAIAAYagAAAAEFJajOYymqRiHrw4tXmMsscA8r'
 +'SX/xoOEvVOjh+yQ9KKtLH49/RoUM36rzYebJniFw=='),

(N'1009', 'Student', 1009,
 'AQAAAAIAAYagAAAAEGl7P3CovXxUUgniFXq3BX1I7J'
 +'V2x+mrxbuxdYeozsbjnFFuTWRvQ93qlf0uxBnUpQ=='),

(N'1010', 'Student', 1010,
 'AQAAAAIAAYagAAAAEAAw81GjPnTBOuZjgleJQ3XB15'
 +'tjv2UW6eGxSXQIdy7YuDXvBbfAb1v5xvzLBArqzA==');
GO

SELECT UserName, Role, RollNumber
FROM dbo.Users;
GO
