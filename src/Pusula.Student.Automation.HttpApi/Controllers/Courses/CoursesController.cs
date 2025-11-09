using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pusula.Student.Automation.Courses;
using Pusula.Student.Automation.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc;

namespace Pusula.Student.Automation.Controllers.Courses
{
    [RemoteService]
    [Area("app")]
    [ControllerName("Courses")]
    [Route("api/app/courses")]
    [Authorize(Roles = "admin,Student")]
    public class CoursesController(ICoursesAppService coursesAppService) : AbpController, ICoursesAppService
    {
        [HttpGet("with-navigation-properties/{id}")]
        public Task<CourseWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id)
            => coursesAppService.GetWithNavigationPropertiesAsync(id);

        [HttpGet]
        public Task<List<CourseWithNavigationPropertiesDto>> GetListAsync([FromQuery] GetCoursesInput input)
            => coursesAppService.GetListAsync(input);

        [HttpGet("{id}")]
        public Task<CourseDto> GetAsync(Guid id)
            => coursesAppService.GetAsync(id);

        [HttpPost]

        public Task<CourseDto> CreateAsync([FromBody] CourseCreateDto input)
            => coursesAppService.CreateAsync(input);

        [HttpPut("{id}")]
       
        public Task<CourseDto> UpdateAsync(Guid id, [FromBody] CourseUpdateDto input)
            => coursesAppService.UpdateAsync(id, input);

        [HttpDelete("{id}")]
       
        public Task DeleteAsync(Guid id)
            => coursesAppService.DeleteAsync(id);

        [HttpGet("teacher-lookups")]
        [Authorize(Roles = "admin,Teacher")]
        public Task<List<LookupDto<Guid>>> GetTeacherLookupAsync()
            => coursesAppService.GetTeacherLookupAsync();
    }
}
