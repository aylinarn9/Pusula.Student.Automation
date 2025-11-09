using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Pusula.Student.Automation.Grades
{
    public interface IGradeRepository : IRepository<Grade, Guid>
    {
        Task<List<Grade>> GetListByStudentCourseIdsAsync(IEnumerable<Guid> studentCourseIds,CancellationToken cancellationToken = default);
    }
}
