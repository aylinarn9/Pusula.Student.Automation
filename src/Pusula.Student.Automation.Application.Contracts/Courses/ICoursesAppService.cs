using Pusula.Student.Automation.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Pusula.Student.Automation.Courses
{
    public interface ICoursesAppService : IApplicationService
    {
        Task<CourseWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id);
        //course kısmında <PagedResultDto yapı eksik digerlerine göre
        Task<List<CourseWithNavigationPropertiesDto>> GetListAsync(GetCoursesInput input);
        Task<CourseDto> GetAsync(Guid id);
        Task<CourseDto> CreateAsync(CourseCreateDto input);
        Task<CourseDto> UpdateAsync(Guid id, CourseUpdateDto input);
        Task DeleteAsync(Guid id);
        Task<List<LookupDto<Guid>>> GetTeacherLookupAsync();
    }
}
