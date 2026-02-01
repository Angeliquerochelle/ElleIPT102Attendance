CREATE PROCEDURE [dbo].[UpdateAttendance]
    @Id INT,
    @StudentId NVARCHAR(50),
    @StudentName NVARCHAR(100),
    @Age INT,
    @Address NVARCHAR(200)
AS
BEGIN
    UPDATE Attendance
    SET
        StudentId = @StudentId,
        StudentName = @StudentName,
        Age = @Age,
        Address = @Address
    WHERE Id = @Id;
END;
GO
