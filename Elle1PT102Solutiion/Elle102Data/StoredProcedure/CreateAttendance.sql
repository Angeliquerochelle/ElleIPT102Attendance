CREATE PROCEDURE [dbo].[CreateAttendance]
    @StudentId NVARCHAR(50),
    @StudentName NVARCHAR(100),
    @Age INT,
    @Address NVARCHAR(200)
AS
BEGIN
    INSERT INTO Attendance (StudentId, StudentName, Age, Address)
    VALUES (@StudentId, @StudentName, @Age, @Address);
END;
GO
