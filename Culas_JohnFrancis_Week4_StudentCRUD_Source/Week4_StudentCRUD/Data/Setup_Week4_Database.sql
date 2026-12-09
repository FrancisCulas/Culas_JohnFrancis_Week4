/*
 ITELEC2 Week 4 - Test Database Setup
 Uses fictional/synthetic records only.
 Run this script in SQL Server Management Studio or Visual Studio SQL Server Object Explorer
 against (localdb)\MSSQLLocalDB.
*/
IF DB_ID(N'ITELEC2_Week4_Test') IS NULL
BEGIN
    CREATE DATABASE ITELEC2_Week4_Test;
END;
GO

USE ITELEC2_Week4_Test;
GO

IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students
    (
        StudentId INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_Students PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Course NVARCHAR(20) NOT NULL,
        YearLevel INT NOT NULL,
        CONSTRAINT CK_Students_YearLevel
            CHECK (YearLevel BETWEEN 1 AND 4)
    );
END;
GO

-- Insert synthetic sample records only when the table is empty.
IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
    INSERT INTO dbo.Students (FullName, Course, YearLevel)
    VALUES
        (N'Maria Santos', N'BSIT', 1),
        (N'Juan Dela Cruz', N'BSIT', 2);
END;
GO

SELECT StudentId, FullName, Course, YearLevel
FROM dbo.Students
ORDER BY StudentId;
GO
