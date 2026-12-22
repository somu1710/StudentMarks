-- Creates the database, the Students table
-- and 10 sample students. Safe to run again.

--IF DB_ID('StudentMarksDb') IS NULL
--    CREATE DATABASE StudentMarksDb;
--GO

USE StudentMarksDb;
GO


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
    ComputerScience INT           NOT NULL,

    CONSTRAINT PK_Students
        PRIMARY KEY (RollNumber),

    CONSTRAINT CK_Students_BloodGroup
        CHECK (BloodGroup IN
        ('A+', 'A-', 'B+', 'B-',
         'AB+', 'AB-', 'O+', 'O-')),

    CONSTRAINT CK_Students_Marks
        CHECK (Tamil BETWEEN 0 AND 100
           AND English BETWEEN 0 AND 100
           AND Maths BETWEEN 0 AND 100
           AND Physics BETWEEN 0 AND 100
           AND Chemistry BETWEEN 0 AND 100
           AND ComputerScience BETWEEN 0 AND 100)
);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Students)
INSERT INTO dbo.Students
(
    RollNumber, Name, Age, Standard,
    School, City, BloodGroup,
    Tamil, English, Maths,
    Physics, Chemistry, ComputerScience
)
VALUES
(1001, N'Arun Kumar', 17, 12,
 N'Govt Boys Hr Sec School',
 N'Tiruvannamalai', 'O+',
 88, 76, 95, 89, 84, 97),

(1002, N'Priya Raman', 17, 12,
 N'Govt Girls Hr Sec School',
 N'Tiruvannamalai', 'B+',
 94, 91, 98, 96, 93, 99),

(1003, N'Karthik Selvam', 18, 12,
 N'City Model Hr Sec School',
 N'Vellore', 'A+',
 67, 58, 49, 52, 61, 73),

(1004, N'Divya Lakshmi', 17, 12,
 N'Lotus Matric Hr Sec School',
 N'Chennai', 'AB+',
 90, 95, 87, 82, 88, 92),

(1005, N'Mohammed Irfan', 17, 12,
 N'Crescent Hr Sec School',
 N'Vellore', 'O-',
 79, 83, 91, 86, 80, 94),

(1006, N'Sangeetha Devi', 18, 12,
 N'Govt Girls Hr Sec School',
 N'Villupuram', 'B-',
 72, 54, 31, 45, 50, 66),

(1007, N'Vignesh Babu', 17, 12,
 N'Riverside Matric School',
 N'Salem', 'A-',
 85, 78, 100, 92, 90, 98),

(1008, N'Mary Angel', 17, 12,
 N'Hillview Hr Sec School',
 N'Coimbatore', 'O+',
 81, 97, 74, 70, 77, 85),

(1009, N'Surya Prakash', 18, 12,
 N'Govt Boys Hr Sec School',
 N'Madurai', 'B+',
 56, 42, 38, 28, 33, 59),

(1010, N'Nandhini Mohan', 17, 12,
 N'Temple City Hr Sec School',
 N'Madurai', 'AB-',
 96, 88, 93, 90, 95, 100);
GO

SELECT * FROM dbo.Students;
GO
