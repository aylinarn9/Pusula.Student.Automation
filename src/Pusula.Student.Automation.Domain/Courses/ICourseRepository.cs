using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories;

namespace Pusula.Student.Automation.Courses
{
    public interface ICourseRepository : IRepository<Course, Guid>
    {
        
        ///  ders listesini döner. 
      
        Task<List<Course>> GetListAsync(
            string? filterText = null,
            string? name = null,
            string? courseCode = null,
            int? credit = null,
            Guid? teacherId = null,
            CourseStatus? status = null,
            CancellationToken cancellationToken = default);

       
        /// Belirli bir dersi ilişkili navigation property’lerle 
        
        Task<CourseWithNavigationProperties> GetWithNavigationPropertiesAsync(
            Guid id,
            CancellationToken cancellationToken = default);

  
        Task DeleteAllAsync(
            string? filterText = null,
            string? name = null,
            string? courseCode = null,
            int? credit = null,
            Guid? teacherId = null,
            CourseStatus? status = null,
            CancellationToken cancellationToken = default);
    }
}
