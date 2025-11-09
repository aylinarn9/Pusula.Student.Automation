using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pusula.Student.Automation.Shared;
using Pusula.Student.Automation.Students;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc;

namespace Pusula.Student.Automation.Controllers.Students
{
    [RemoteService]
    [Area("app")]
    [ControllerName("Students")]
    [Route("api/app/students")]
    [Authorize(Roles = "admin,Teacher,Student")]
    public class StudentsController(IStudentsAppService studentsAppService) : AbpController, IStudentsAppService
    {
        [HttpGet("with-navigation-properties/{id}")]
        public Task<StudentWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id)
            => studentsAppService.GetWithNavigationPropertiesAsync(id);

        [HttpGet]
        public Task<List<StudentWithNavigationPropertiesDto>> GetListAsync([FromQuery] GetStudentsInput input)
            => studentsAppService.GetListAsync(input);

        [HttpGet("{id}")]
        public Task<StudentDto> GetAsync(Guid id)
            => studentsAppService.GetAsync(id);

        [HttpPost]
        [Authorize(Roles = "admin,Teacher")]
        public Task<StudentDto> CreateAsync([FromBody] StudentCreateDto input)
            => studentsAppService.CreateAsync(input);

        [HttpPut("{id}")]
        [Authorize(Roles = "admin,Teacher")]
        public Task<StudentDto> UpdateAsync(Guid id, [FromBody] StudentUpdateDto input)
            => studentsAppService.UpdateAsync(id, input);

        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public Task DeleteAsync(Guid id)
            => studentsAppService.DeleteAsync(id);

        [HttpGet("lookup")]
        public Task<List<LookupDto<Guid>>> GetStudentLookupAsync()
            => studentsAppService.GetStudentLookupAsync();
    }
}
