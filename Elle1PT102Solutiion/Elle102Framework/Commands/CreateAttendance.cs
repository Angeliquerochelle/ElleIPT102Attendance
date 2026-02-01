using System.Threading.Tasks;
using ElleIPT102Domain.Commands;
using ElleIPT102Domain.Models;
using Elle102Framework.Extensions;
using ElleIPT102Repository.Interfaces;

namespace Elle102Framework.Commands
{
    public class CreateAttendance : ICreateAttendance
    {
        private readonly string _connectionName = "DefaultConnection";
        private readonly string _storedProcedureName = "[dbo].[CreateAttendance]";
        private readonly IRepository _repository;

        public CreateAttendance(IRepository repository)
        {
            _repository = repository;
        }

        public async Task<bool> ExecuteAsync(AttendanceModel model)
        {
            var parameters = model.ToAttendanceDynamicParameters();
            return await _repository.SaveDataAsync(
                _connectionName,
                _storedProcedureName,
                parameters
            );
        }
    }
}
