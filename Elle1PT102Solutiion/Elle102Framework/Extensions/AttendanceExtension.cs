using System.Data;
using Dapper;
using ElleIPT102Domain.Models;

namespace Elle102Framework.Extensions
{
    public static class AttendanceExtension
    {
        public static DynamicParameters ToAttendanceDynamicParameters(this AttendanceModel model)
        {
            var p = new DynamicParameters();

            p.Add("@StudentId", model.StudentId, DbType.String, ParameterDirection.Input);
            p.Add("@StudentName", model.StudentName, DbType.String, ParameterDirection.Input);
            p.Add("@Age", model.Age, DbType.Int32, ParameterDirection.Input);
            p.Add("@Address", model.Address, DbType.String, ParameterDirection.Input);

            return p;
        }

             public static DynamicParameters ToDynamicParameters(this string value, string name)
        {
            var paremeters = new DynamicParameters();

            paremeters.Add($"@{name}", value, DbType.String, ParameterDirection.Input);

            return paremeters;
        }
    }
}
