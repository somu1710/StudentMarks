-- ONE script for the whole database.
-- It works for a new database and also upgrades
-- the old one. Safe to run again.
-- Your students, marks and passwords stay.
--
-- How to run: click on an empty line so that
-- nothing is highlighted, then press F5.
--
-- Sample logins (for learning only):
--   teacher       Teacher@123
--   1001 to 1020  Student@1001 to Student@1020

IF DB_ID('StudentMarksDb') IS NULL
    CREATE DATABASE StudentMarksDb;
GO

USE StudentMarksDb;
GO

---------------------------------------------
-- 1. Students table
---------------------------------------------

IF OBJECT_ID('dbo.Students') IS NULL
CREATE TABLE dbo.Students
(
    RollNumber      INT           NOT NULL,
    Name            NVARCHAR(100) NOT NULL,
    Age             INT           NOT NULL,
    Standard        INT           NOT NULL,
    School          NVARCHAR(150) NOT NULL,
    City            NVARCHAR(50)  NOT NULL,
    BloodGroup      VARCHAR(3)    NOT NULL,

    Tamil           INT           NOT NULL,
    English         INT           NOT NULL,
    Maths           INT           NOT NULL,
    Physics         INT           NOT NULL,
    Chemistry       INT           NOT NULL,

    -- A student has only one of these two.
    ComputerScience INT           NULL,
    Biology         INT           NULL,

    StudyGroup      VARCHAR(20)   NOT NULL,
    Attendance      DECIMAL(4,1)  NOT NULL,

    CONSTRAINT PK_Students
        PRIMARY KEY (RollNumber),

    CONSTRAINT CK_Students_BloodGroup
        CHECK (BloodGroup IN
        ('A+', 'A-', 'B+', 'B-',
         'AB+', 'AB-', 'O+', 'O-'))
);
GO

---------------------------------------------
-- 2. Upgrade the old table (10 students,
--    no Biology, group or attendance)
---------------------------------------------

SET XACT_ABORT ON;

IF COL_LENGTH('dbo.Students', 'Biology') IS NULL
BEGIN
    BEGIN TRANSACTION;

    -- A column used in a CHECK cannot be
    -- altered, so remove the CHECK first.
    IF OBJECT_ID('dbo.CK_Students_Marks')
       IS NOT NULL
        ALTER TABLE dbo.Students
        DROP CONSTRAINT CK_Students_Marks;

    ALTER TABLE dbo.Students
    ALTER COLUMN ComputerScience INT NULL;

    -- All old students are Computer Maths.
    ALTER TABLE dbo.Students ADD
        Biology INT NULL,
        StudyGroup VARCHAR(20) NOT NULL
            CONSTRAINT DF_Students_Group
            DEFAULT 'Computer Maths',
        Attendance DECIMAL(4,1) NOT NULL
            CONSTRAINT DF_Students_Attendance
            DEFAULT 0;

    -- The defaults were only for old rows.
    ALTER TABLE dbo.Students
    DROP CONSTRAINT DF_Students_Group;

    ALTER TABLE dbo.Students
    DROP CONSTRAINT DF_Students_Attendance;

    COMMIT TRANSACTION;
END
GO

---------------------------------------------
-- 3. Rules for marks, group and attendance
---------------------------------------------

IF OBJECT_ID('dbo.CK_Students_Marks') IS NULL
ALTER TABLE dbo.Students
ADD CONSTRAINT CK_Students_Marks
CHECK (Tamil BETWEEN 0 AND 100
   AND English BETWEEN 0 AND 100
   AND Maths BETWEEN 0 AND 100
   AND Physics BETWEEN 0 AND 100
   AND Chemistry BETWEEN 0 AND 100
   AND ComputerScience BETWEEN 0 AND 100
   AND Biology BETWEEN 0 AND 100);
GO

IF OBJECT_ID('dbo.CK_Students_Group') IS NULL
ALTER TABLE dbo.Students
ADD CONSTRAINT CK_Students_Group
CHECK
(
    (StudyGroup = 'Computer Maths'
     AND ComputerScience IS NOT NULL
     AND Biology IS NULL)
    OR
    (StudyGroup = 'Maths Biology'
     AND Biology IS NOT NULL
     AND ComputerScience IS NULL)
);
GO

IF OBJECT_ID('dbo.CK_Students_Attendance') IS NULL
ALTER TABLE dbo.Students
ADD CONSTRAINT CK_Students_Attendance
CHECK (Attendance BETWEEN 0 AND 100);
GO

---------------------------------------------
-- 4. The 20 students
---------------------------------------------

DROP TABLE IF EXISTS #Seed;
GO

CREATE TABLE #Seed
(
    RollNumber      INT,
    Name            NVARCHAR(100),
    Age             INT,
    City            NVARCHAR(50),
    BloodGroup      VARCHAR(3),
    Tamil           INT,
    English         INT,
    Maths           INT,
    Physics         INT,
    Chemistry       INT,
    ComputerScience INT,
    Biology         INT,
    Attendance      DECIMAL(4,1)
);
GO

-- Computer Maths: no Biology mark
INSERT INTO #Seed
(
    RollNumber, Name, Age, City, BloodGroup,
    Tamil, English, Maths, Physics, Chemistry,
    ComputerScience, Biology, Attendance
)
VALUES
(1001, N'Arun Kumar', 17,
 N'Tiruvannamalai', 'O+',
 88, 76, 95, 89, 84, 97, NULL, 94.5),
(1002, N'Priya Raman', 17,
 N'Tiruvannamalai', 'B+',
 94, 91, 98, 96, 93, 99, NULL, 97.0),
(1003, N'Karthik Selvam', 18,
 N'Vellore', 'A+',
 67, 58, 49, 52, 61, 73, NULL, 82.5),
(1004, N'Divya Lakshmi', 17,
 N'Chennai', 'AB+',
 90, 95, 87, 82, 88, 92, NULL, 95.0),
(1005, N'Mohammed Irfan', 17,
 N'Vellore', 'O-',
 79, 83, 91, 86, 80, 94, NULL, 91.5),
(1006, N'Sangeetha Devi', 18,
 N'Villupuram', 'B-',
 72, 54, 31, 45, 50, 66, NULL, 78.0),
(1007, N'Vignesh Babu', 17,
 N'Salem', 'A-',
 85, 78, 100, 92, 90, 98, NULL, 96.5),
(1008, N'Mary Angel', 17,
 N'Coimbatore', 'O+',
 81, 97, 74, 70, 77, 85, NULL, 90.0),
(1009, N'Surya Prakash', 18,
 N'Madurai', 'B+',
 56, 42, 38, 28, 33, 59, NULL, 74.5),
(1010, N'Nandhini Mohan', 17,
 N'Madurai', 'AB-',
 96, 88, 93, 90, 95, 100, NULL, 98.0);
GO

-- Maths Biology: no Computer Science mark
INSERT INTO #Seed
(
    RollNumber, Name, Age, City, BloodGroup,
    Tamil, English, Maths, Physics, Chemistry,
    ComputerScience, Biology, Attendance
)
VALUES
(1011, N'Harini Sundar', 17,
 N'Tiruvannamalai', 'A+',
 93, 89, 94, 91, 96, NULL, 98, 97.5),
(1012, N'Ashwin Raj', 17,
 N'Chennai', 'O+',
 82, 86, 79, 75, 81, NULL, 88, 92.0),
(1013, N'Fathima Begum', 17,
 N'Vellore', 'B+',
 91, 94, 85, 88, 92, NULL, 95, 96.0),
(1014, N'Gokul Nathan', 18,
 N'Salem', 'O+',
 64, 51, 42, 47, 55, NULL, 62, 81.0),
(1015, N'Keerthana Bala', 17,
 N'Coimbatore', 'AB+',
 97, 92, 99, 95, 98, NULL, 100, 99.0),
(1016, N'Joseph Daniel', 17,
 N'Madurai', 'A-',
 76, 88, 71, 68, 74, NULL, 80, 89.5),
(1017, N'Revathi Murugan', 17,
 N'Villupuram', 'B+',
 87, 73, 66, 72, 79, NULL, 84, 93.0),
(1018, N'Sanjay Krishnan', 18,
 N'Tiruvannamalai', 'O-',
 58, 49, 29, 36, 41, NULL, 53, 76.5),
(1019, N'Meena Kumari', 17,
 N'Salem', 'A+',
 89, 81, 83, 78, 86, NULL, 91, 94.0),
(1020, N'Naveen Chandran', 17,
 N'Chennai', 'B-',
 80, 77, 88, 84, 82, NULL, 87, 90.5);
GO

-- Add only the students who are not there.
-- Marks already changed by a teacher stay.
INSERT INTO dbo.Students
(
    RollNumber, Name, Age, Standard,
    School, City, BloodGroup,
    Tamil, English, Maths, Physics, Chemistry,
    ComputerScience, Biology,
    StudyGroup, Attendance
)
SELECT
    s.RollNumber, s.Name, s.Age, 12,
    N'AVM Matriculation School',
    s.City, s.BloodGroup,
    s.Tamil, s.English, s.Maths,
    s.Physics, s.Chemistry,
    s.ComputerScience, s.Biology,
    CASE
        WHEN s.Biology IS NULL
        THEN 'Computer Maths'
        ELSE 'Maths Biology'
    END,
    s.Attendance
FROM #Seed AS s
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Students AS t
    WHERE t.RollNumber = s.RollNumber
);
GO

-- Old rows: fill attendance if it is empty.
UPDATE t
SET t.Attendance = s.Attendance
FROM dbo.Students AS t
INNER JOIN #Seed AS s
    ON s.RollNumber = t.RollNumber
WHERE t.Attendance = 0;
GO

-- Same school for all students.
UPDATE dbo.Students
SET School = N'AVM Matriculation School';
GO

DROP TABLE #Seed;
GO

---------------------------------------------
-- 5. Users table for login
---------------------------------------------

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

DROP TABLE IF EXISTS #SeedUsers;
GO

CREATE TABLE #SeedUsers
(
    UserName     NVARCHAR(50),
    Role         VARCHAR(20),
    RollNumber   INT,
    PasswordHash VARCHAR(200)
);
GO

-- Only the hash is stored, never the password.
INSERT INTO #SeedUsers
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
 +'tjv2UW6eGxSXQIdy7YuDXvBbfAb1v5xvzLBArqzA=='),

(N'1011', 'Student', 1011,
 'AQAAAAIAAYagAAAAENwu0ZtXRi97FeAYMxlJllWh2g'
 +'rygsFgC1NRHjrVvSkqzzNUXrj9ro+NTUuMyrNWQg=='),

(N'1012', 'Student', 1012,
 'AQAAAAIAAYagAAAAEIzIljvnP2ImyHyVQEDX+Nr0OP'
 +'2TDtTA/6/9u0j6D8drNTjiLhISDpar0sfJADiOiw=='),

(N'1013', 'Student', 1013,
 'AQAAAAIAAYagAAAAEHW79yuefpYlqFxMbkSZJOnIW2'
 +'QFk2AE7V2JQ/RmKRz0jVuVbnYhewqdk4vhsFumjw=='),

(N'1014', 'Student', 1014,
 'AQAAAAIAAYagAAAAEBSM7cnqNR/iNNfcY9hYPtJH61'
 +'hsDcfxQvCO73JwNNHiYjnt0eaL4fRx28AGmvNlVQ=='),

(N'1015', 'Student', 1015,
 'AQAAAAIAAYagAAAAEMG9rjGKFk8OPf0IQJ+m1egP6S'
 +'oVlMEr0it/s/iC8j94BNgFqYUw8ODVym9wzldKKg=='),

(N'1016', 'Student', 1016,
 'AQAAAAIAAYagAAAAEA0R+/B6ZuCDao0vC1+/1JbKmd'
 +'C3QRDHnpJOHW851uWA/3VYbUPGsnwA0thl5kU20g=='),

(N'1017', 'Student', 1017,
 'AQAAAAIAAYagAAAAEE64f3kkkCmN8t66Z5E0sZcI7w'
 +'tQp4kQxutxydm0/BrE5vdPiWbhCnwP9/jG+EsG7w=='),

(N'1018', 'Student', 1018,
 'AQAAAAIAAYagAAAAED3ePJlB7or/QCuUtM0EeI3sen'
 +'WUq/IqdkKIItV9zowJ6jWtT+wHGVQQKP76CEPSyA=='),

(N'1019', 'Student', 1019,
 'AQAAAAIAAYagAAAAECXQ2IHAZqewaBu7igeVzHRfrr'
 +'QCktQbrHg0w5u0fOR6FsKEM4Ua3M2/8ZOuvfdAbQ=='),

(N'1020', 'Student', 1020,
 'AQAAAAIAAYagAAAAEJlwvWANVeHVW4OcpzKgreSeU+'
 +'jV95Soed/mDHK0H30CBJP83CnvMTpmyl9DBLVINw==');
GO

-- Add only the logins that are not there.
INSERT INTO dbo.Users
(
    UserName, Role, RollNumber, PasswordHash
)
SELECT
    s.UserName, s.Role,
    s.RollNumber, s.PasswordHash
FROM #SeedUsers AS s
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Users AS u
    WHERE u.UserName = s.UserName
);
GO

DROP TABLE #SeedUsers;
GO

---------------------------------------------
-- 6. Account lock: 5 wrong passwords
---------------------------------------------

-- LockedUntil is UTC time. NULL: not locked.
IF COL_LENGTH('dbo.Users', 'FailedCount') IS NULL
ALTER TABLE dbo.Users ADD
    FailedCount INT NOT NULL
        CONSTRAINT DF_Users_FailedCount DEFAULT 0,
    LockedUntil DATETIME2(0) NULL;
GO

---------------------------------------------
-- 7. Who changed which mark, and when
---------------------------------------------

IF OBJECT_ID('dbo.MarksHistory') IS NULL
CREATE TABLE dbo.MarksHistory
(
    HistoryId  INT IDENTITY(1,1) NOT NULL,
    RollNumber INT               NOT NULL,
    Subject    VARCHAR(30)       NOT NULL,
    OldMark    INT               NOT NULL,
    NewMark    INT               NOT NULL,
    ChangedBy  NVARCHAR(50)      NOT NULL,
    ChangedAt  DATETIME2(0)      NOT NULL,

    CONSTRAINT PK_MarksHistory
        PRIMARY KEY (HistoryId),

    CONSTRAINT FK_MarksHistory_Students
        FOREIGN KEY (RollNumber)
        REFERENCES dbo.Students (RollNumber)
);
GO

-- We always search history by roll number.
IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_MarksHistory_RollNumber'
)
CREATE INDEX IX_MarksHistory_RollNumber
ON dbo.MarksHistory (RollNumber);
GO

---------------------------------------------
-- 8. View: total and pass or fail
---------------------------------------------

-- COALESCE takes the first value that is not
-- NULL: Computer Science or Biology.
-- Pass mark 35 is also in StudentService.cs.
CREATE OR ALTER VIEW dbo.StudentResults
AS
SELECT
    RollNumber,
    Name,
    City,
    StudyGroup,
    Attendance,
    Tamil + English + Maths
        + Physics + Chemistry
        + COALESCE(ComputerScience, Biology)
        AS Total,
    CASE
        WHEN Tamil >= 35
         AND English >= 35
         AND Maths >= 35
         AND Physics >= 35
         AND Chemistry >= 35
         AND COALESCE(ComputerScience, Biology)
             >= 35
        THEN 1
        ELSE 0
    END AS Passed
FROM dbo.Students;
GO

---------------------------------------------
-- 9. Stored procedure for the dashboard
---------------------------------------------

-- Returns three results in one call.
CREATE OR ALTER PROCEDURE dbo.GetDashboard
AS
BEGIN
    SET NOCOUNT ON;

    -- Result 1: the whole class
    SELECT
        COUNT(*) AS StudentCount,
        COALESCE(SUM(Passed), 0) AS PassedCount,
        CAST(COALESCE(AVG(Total * 1.0), 0)
            AS DECIMAL(5,1)) AS AverageTotal,
        CAST(COALESCE(AVG(Attendance), 0)
            AS DECIMAL(4,1)) AS AverageAttendance
    FROM dbo.StudentResults;

    -- Result 2: each group
    SELECT
        StudyGroup,
        COUNT(*) AS StudentCount,
        SUM(Passed) AS PassedCount,
        CAST(AVG(Total * 1.0)
            AS DECIMAL(5,1)) AS AverageTotal
    FROM dbo.StudentResults
    GROUP BY StudyGroup
    ORDER BY StudyGroup;

    -- Result 3: first 5 ranks.
    -- Same total gets the same rank.
    WITH Ranked AS
    (
        SELECT
            RANK() OVER (ORDER BY Total DESC)
                AS Position,
            RollNumber, Name, StudyGroup, Total
        FROM dbo.StudentResults
        WHERE Passed = 1
    )
    SELECT Position, RollNumber, Name,
           StudyGroup, Total
    FROM Ranked
    WHERE Position <= 5
    ORDER BY Position, Name;
END;
GO

---------------------------------------------
-- 10. Check: 20 students and 21 users
---------------------------------------------

SELECT
    (SELECT COUNT(*) FROM dbo.Students)
        AS StudentCount,
    (SELECT COUNT(*) FROM dbo.Users)
        AS UserCount;

SELECT RollNumber, Name, StudyGroup,
       Attendance, School
FROM dbo.Students
ORDER BY RollNumber;
GO
