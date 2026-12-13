
USE SchoolDB;
GO

SELECT 
    Classes.ClassName,
    Employees.Firstname + ' ' + Employees.Lastname AS ResponsibleTeacher,
    COUNT(Students.StudentId) AS NumberOfStudents
FROM Classes
LEFT JOIN Employees ON Classes.ClassResponsId = Employees.EmployeeId
LEFT JOIN Students ON Classes.ClassId = Students.ClassId
GROUP BY Classes.ClassName, Employees.Firstname, Employees.Lastname
ORDER BY Classes.ClassName;



SELECT 
    Courses.CourseName,
    AVG(CASE Grades.Grade
        WHEN 'A' THEN 20.0 WHEN 'B' THEN 17.5 WHEN 'C' THEN 15.0
        WHEN 'D' THEN 12.5 WHEN 'E' THEN 10.0 WHEN 'F' THEN 0.0
    END) AS AverageGrade,
    MAX(CASE Grades.Grade
        WHEN 'A' THEN 20.0 WHEN 'B' THEN 17.5 WHEN 'C' THEN 15.0
        WHEN 'D' THEN 12.5 WHEN 'E' THEN 10.0 WHEN 'F' THEN 0.0
    END) AS HighestGrade,
    MIN(CASE Grades.Grade
        WHEN 'A' THEN 20.0 WHEN 'B' THEN 17.5 WHEN 'C' THEN 15.0
        WHEN 'D' THEN 12.5 WHEN 'E' THEN 10.0 WHEN 'F' THEN 0.0
    END) AS LowestGrade
FROM Courses
LEFT JOIN Grades ON Courses.CourseID = Grades.InCourseId
GROUP BY Courses.CourseName;


