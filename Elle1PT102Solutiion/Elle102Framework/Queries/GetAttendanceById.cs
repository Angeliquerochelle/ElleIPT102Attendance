using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ElleIPT102Domain.Models;
using ElleIPT102Repository.Interfaces;
using Elle102Framework.Extensions;
namespace Elle102Framework.Queries;

public class GetAttendanceById
{
    private readonly string _connectionName;
    private readonly string _storedProcedureName;
    private readonly IRepository _reposository;

    public GetAttendanceById(IRepository reposository)
    {
        _connectionName = "DefaultConnection";
        _storedProcedureName = "[dbo].[GetAttendanceById]";
        _reposository = reposository;
    }

    public async Task<AttendanceModel?> ExecuteAsync(string id)
    {
        var parameters = id.ToDynamicParameters("Id");
        var result = await _reposository.GetDataAsync<AttendanceModel>(_connectionName, _storedProcedureName, parameters);

        return result.FirstOrDefault();
    }
}
