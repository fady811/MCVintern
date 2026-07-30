-- ============================================================
-- Student Management Database - Full SQL Script
-- ============================================================

-- ============================================================
-- PART 1: DATABASE AND TABLES
-- ============================================================

-- Task 1: Create Database
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'StudentManagementDb')
    DROP DATABASE StudentManagementDb;
GO

CREATE DATABASE StudentManagementDb;
GO

USE StudentManagementDb;
GO

-- Task 2: Create Departments Table
CREATE TABLE Departments (
    Id            INT           IDENTITY(1,1) PRIMARY KEY,
    Name          NVARCHAR(100) NOT NULL,
    CreationDate  DATETIME      DEFAULT GETDATE()
);
GO

-- Task 3: Create Students Table
CREATE TABLE Students (
    Id            INT           IDENTITY(1,1) PRIMARY KEY,
    Name          NVARCHAR(100) NOT NULL,
    Age           INT           NOT NULL,
    Email         NVARCHAR(150),
    DepartmentId  INT           NOT NULL,
    CreationDate  DATETIME      DEFAULT GETDATE(),
    CONSTRAINT FK_Students_Departments FOREIGN KEY (DepartmentId)
        REFERENCES Departments(Id)
);
GO

-- ============================================================
-- Task 4: Insert Departments Data (at least 5)
-- ============================================================
INSERT INTO Departments (Name) VALUES
    ('IT'),
    ('HR'),
    ('Finance'),
    ('Sales'),
    ('Marketing');
GO

-- ============================================================
-- Task 5: Insert Students Data (at least 15)
-- ============================================================
INSERT INTO Students (Name, Age, Email, DepartmentId) VALUES
    ('Ahmed Ali',       20, 'ahmed.ali@email.com',       1),  -- IT
    ('Sara Mohamed',    22, 'sara.m@email.com',           1),  -- IT
    ('Omar Hassan',     19, 'omar.h@email.com',           1),  -- IT
    ('Nour Ibrahim',    21, 'nour.i@email.com',           2),  -- HR
    ('Youssef Khaled',  18, 'youssef.k@email.com',        2),  -- HR
    ('Layla Ahmed',     24, 'layla.a@email.com',           2),  -- HR
    ('Khaled Samir',    23, 'khaled.s@email.com',          3),  -- Finance
    ('Mona Tarek',      25, 'mona.t@email.com',            3),  -- Finance
    ('Hassan Farid',    20, 'hassan.f@email.com',          3),  -- Finance
    ('Dina Mahmoud',    19, 'dina.m@email.com',            4),  -- Sales
    ('Tariq Nasser',    22, 'tariq.n@email.com',           4),  -- Sales
    ('Rania Saleh',     21, 'rania.s@email.com',           4),  -- Sales
    ('Ahmed Fouad',     18, 'ahmed.f@email.com',           5),  -- Marketing
    ('Hana Youssef',    23, 'hana.y@email.com',            5),  -- Marketing
    ('Samer Zaki',      20, 'samer.z@email.com',           5);  -- Marketing
GO

-- ============================================================
-- PART 2: SELECT, SEARCH, FILTER, AND STATISTICS
-- ============================================================

-- Task 6: Select All Students
SELECT
    s.Id           AS StudentId,
    s.Name         AS StudentName,
    s.Age,
    s.Email,
    d.Name         AS DepartmentName
FROM Students s
INNER JOIN Departments d ON s.DepartmentId = d.Id;
GO

-- Task 7: Filter Students By Age (18 to 22), sorted by age
SELECT
    s.Id           AS StudentId,
    s.Name         AS StudentName,
    s.Age,
    s.Email,
    d.Name         AS DepartmentName
FROM Students s
INNER JOIN Departments d ON s.DepartmentId = d.Id
WHERE s.Age BETWEEN 18 AND 22
ORDER BY s.Age;
GO

-- Task 8: Search Students By Name (contains 'Ahmed')
SELECT
    s.Id           AS StudentId,
    s.Name         AS StudentName,
    s.Age,
    s.Email,
    d.Name         AS DepartmentName
FROM Students s
INNER JOIN Departments d ON s.DepartmentId = d.Id
WHERE s.Name LIKE '%Ahmed%';
GO

-- Task 9: Search By Student Name OR Department Name
DECLARE @SearchText NVARCHAR(100) = 'IT';

SELECT
    s.Name         AS StudentName,
    s.Age,
    s.Email,
    d.Name         AS DepartmentName
FROM Students s
INNER JOIN Departments d ON s.DepartmentId = d.Id
WHERE s.Name LIKE '%' + @SearchText + '%'
   OR d.Name LIKE '%' + @SearchText + '%';
GO

-- Task 10: Count Students In Each Department
SELECT
    d.Name         AS DepartmentName,
    COUNT(s.Id)    AS StudentsCount
FROM Departments d
LEFT JOIN Students s ON s.DepartmentId = d.Id
GROUP BY d.Name;
GO

-- Task 11: Department Statistics
SELECT
    d.Name         AS DepartmentName,
    COUNT(s.Id)    AS StudentsCount,
    AVG(s.Age)     AS AverageAge,
    MAX(s.Age)     AS OldestAge,
    MIN(s.Age)     AS YoungestAge
FROM Departments d
LEFT JOIN Students s ON s.DepartmentId = d.Id
GROUP BY d.Name;
GO

-- Task 12: Highest And Lowest Department(s)
WITH DeptCounts AS (
    SELECT
        d.Name      AS DepartmentName,
        COUNT(s.Id) AS StudentsCount
    FROM Departments d
    LEFT JOIN Students s ON s.DepartmentId = d.Id
    GROUP BY d.Name
)
SELECT
    DepartmentName,
    StudentsCount,
    CASE
        WHEN StudentsCount = (SELECT MAX(StudentsCount) FROM DeptCounts) THEN 'Highest'
        WHEN StudentsCount = (SELECT MIN(StudentsCount) FROM DeptCounts) THEN 'Lowest'
    END AS Rank
FROM DeptCounts
WHERE StudentsCount = (SELECT MAX(StudentsCount) FROM DeptCounts)
   OR StudentsCount = (SELECT MIN(StudentsCount) FROM DeptCounts);
GO

-- ============================================================
-- PART 3: UPDATE AND DELETE
-- ============================================================

-- Task 13: Update Student Data by StudentId
UPDATE Students
SET
    Name         = 'Ahmed Ali Updated',
    Age          = 21,
    Email        = 'ahmed.ali.updated@email.com',
    DepartmentId = 2
WHERE Id = 1;
GO

-- Task 14: Delete Student by StudentId
DELETE FROM Students
WHERE Id = 15;
GO

-- ============================================================
-- PART 4: STORED PROCEDURES
-- ============================================================

-- Task 15: Insert New Department
CREATE OR ALTER PROCEDURE sp_InsertDepartment
    @DepartmentName NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Departments (Name)
    VALUES (@DepartmentName);
END;
GO

-- Task 16: Insert New Student (with DepartmentId validation)
CREATE OR ALTER PROCEDURE sp_InsertStudent
    @StudentName  NVARCHAR(100),
    @Age          INT,
    @Email        NVARCHAR(150),
    @DepartmentId INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Departments WHERE Id = @DepartmentId)
    BEGIN
        RAISERROR('DepartmentId does not exist.', 16, 1);
        RETURN;
    END

    INSERT INTO Students (Name, Age, Email, DepartmentId)
    VALUES (@StudentName, @Age, @Email, @DepartmentId);
END;
GO

-- Task 17: Edit Student
CREATE OR ALTER PROCEDURE sp_UpdateStudent
    @StudentId    INT,
    @StudentName  NVARCHAR(100),
    @Age          INT,
    @Email        NVARCHAR(150),
    @DepartmentId INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Students
    SET
        Name         = @StudentName,
        Age          = @Age,
        Email        = @Email,
        DepartmentId = @DepartmentId
    WHERE Id = @StudentId;
END;
GO

-- Task 18: Delete Student
CREATE OR ALTER PROCEDURE sp_DeleteStudent
    @StudentId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Students
    WHERE Id = @StudentId;
END;
GO

-- Task 19: Get All Students
CREATE OR ALTER PROCEDURE sp_GetAllStudents
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        s.Name         AS StudentName,
        s.Age,
        s.Email,
        d.Name         AS DepartmentName
    FROM Students s
    INNER JOIN Departments d ON s.DepartmentId = d.Id;
END;
GO

-- Task 20: Search Students by name or department name
CREATE OR ALTER PROCEDURE sp_SearchStudents
    @SearchText NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        s.Name         AS StudentName,
        s.Age,
        s.Email,
        d.Name         AS DepartmentName
    FROM Students s
    INNER JOIN Departments d ON s.DepartmentId = d.Id
    WHERE s.Name LIKE '%' + @SearchText + '%'
       OR d.Name LIKE '%' + @SearchText + '%';
END;
GO

-- Task 21: Department Statistics
CREATE OR ALTER PROCEDURE sp_GetDepartmentStatistics
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        d.Name         AS DepartmentName,
        COUNT(s.Id)    AS StudentsCount,
        AVG(s.Age)     AS AverageAge,
        MAX(s.Age)     AS OldestAge,
        MIN(s.Age)     AS YoungestAge
    FROM Departments d
    LEFT JOIN Students s ON s.DepartmentId = d.Id
    GROUP BY d.Name;
END;
GO

-- Task 22: Highest and Lowest Departments
CREATE OR ALTER PROCEDURE sp_GetHighestAndLowestDepartments
AS
BEGIN
    SET NOCOUNT ON;
    WITH DeptCounts AS (
        SELECT
            d.Name      AS DepartmentName,
            COUNT(s.Id) AS StudentsCount
        FROM Departments d
        LEFT JOIN Students s ON s.DepartmentId = d.Id
        GROUP BY d.Name
    )
    SELECT
        DepartmentName,
        StudentsCount,
        CASE
            WHEN StudentsCount = (SELECT MAX(StudentsCount) FROM DeptCounts) THEN 'Highest'
            WHEN StudentsCount = (SELECT MIN(StudentsCount) FROM DeptCounts) THEN 'Lowest'
        END AS Rank
    FROM DeptCounts
    WHERE StudentsCount = (SELECT MAX(StudentsCount) FROM DeptCounts)
       OR StudentsCount = (SELECT MIN(StudentsCount) FROM DeptCounts);
END;
GO

-- ============================================================
-- PART 5: VIEWS
-- ============================================================

-- Task 23: View for Student Details
CREATE OR ALTER VIEW vw_StudentDetails AS
SELECT
    s.Id           AS StudentId,
    s.Name         AS StudentName,
    s.Age,
    s.Email,
    d.Name         AS DepartmentName
FROM Students s
INNER JOIN Departments d ON s.DepartmentId = d.Id;
GO

-- Task 24: View for Department Statistics
CREATE OR ALTER VIEW vw_DepartmentStatistics AS
SELECT
    d.Name         AS DepartmentName,
    COUNT(s.Id)    AS StudentsCount,
    AVG(s.Age)     AS AverageAge,
    MAX(s.Age)     AS OldestAge,
    MIN(s.Age)     AS YoungestAge
FROM Departments d
LEFT JOIN Students s ON s.DepartmentId = d.Id
GROUP BY d.Name;
GO

-- ============================================================
-- VERIFY VIEWS AND PROCEDURES
-- ============================================================

SELECT * FROM vw_StudentDetails;
GO

SELECT * FROM vw_DepartmentStatistics;
GO

EXEC sp_GetAllStudents;
GO

EXEC sp_GetDepartmentStatistics;
GO

EXEC sp_GetHighestAndLowestDepartments;
GO

EXEC sp_SearchStudents @SearchText = 'Ahmed';
GO

EXEC sp_InsertDepartment @DepartmentName = 'Operations';
GO

EXEC sp_InsertStudent
    @StudentName  = 'Test Student',
    @Age          = 20,
    @Email        = 'test@email.com',
    @DepartmentId = 1;
GO

-- ============================================================
-- END OF SCRIPT
-- ============================================================
