using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Pusula.Student.Automation.Attendances
{
    public interface IAttendanceRepository : IRepository<Attendance, Guid>
    {
        Task<List<Attendance>> GetListByStudentCourseIdsAsync(IEnumerable<Guid> studentCourseIds,CancellationToken cancellationToken = default);
    }
}
