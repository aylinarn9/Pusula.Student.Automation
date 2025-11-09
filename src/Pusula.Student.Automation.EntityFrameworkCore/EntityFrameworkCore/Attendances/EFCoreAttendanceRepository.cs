using Pusula.Student.Automation.Attendances;
using Pusula.Student.Automation.Grades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Pusula.Student.Automation.EntityFrameworkCore.Attendances
{
    public class EFCoreAttendanceRepository(IDbContextProvider<AutomationDbContext> dbContextProvider) : EfCoreRepository<AutomationDbContext, Attendance, Guid>(dbContextProvider), IAttendanceRepository
    {
        public async Task<List<Attendance>> GetListByStudentCourseIdsAsync(IEnumerable<Guid> studentCourseIds, CancellationToken cancellationToken = default)
        {
            var ctx = await GetDbContextAsync();
            var ids = studentCourseIds?.ToList() ?? [];
            return await Task.FromResult(
                ctx.Attendances.Where(a => ids.Contains(a.StudentCourseId)).ToList()
            );
        }
    }
}
