CREATE PROCEDURE [dbo].[GetAttendance]
    @Age INT
AS
BEGIN
    SELECT *
    FROM Attendance
    WHERE Age = @Age;
END;
GO
