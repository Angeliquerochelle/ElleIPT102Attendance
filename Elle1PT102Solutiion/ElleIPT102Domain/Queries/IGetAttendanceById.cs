using ElleIPT102Domain.Models;

namespace Elle102Domain.Queries;

public interface IGetAttendanceById
{
    Task<AttendanceModel?> ExecuteAsync(string id);

}
