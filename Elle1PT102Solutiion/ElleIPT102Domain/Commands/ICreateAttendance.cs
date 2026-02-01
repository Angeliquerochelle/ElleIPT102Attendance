using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ElleIPT102Domain.Models;


namespace ElleIPT102Domain.Commands
{
    public interface ICreateAttendance
    {
        Task<bool> ExecuteAsync(AttendanceModel model);

    }
}
