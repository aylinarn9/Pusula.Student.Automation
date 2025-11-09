using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pusula.Student.Automation.Courses;
using Pusula.Student.Automation.Shared;
using Pusula.Student.Automation.Teachers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.AspNetCore.Mvc;

namespace Pusula.Student.Automation.Controllers.Teachers
{
    [RemoteService]
    [Area("app")]
    [ControllerName("Teachers")]
    [Route("api/app/teachers")]
    [Authorize(Roles = "admin,Teacher")]
    public class TeachersController(ITeachersAppService teachersAppService) : AbpController, ITeachersAppService
    {
        // 🔹 Öğretmeni navigation property’leriyle getir
        [HttpGet("with-navigation-properties/{id}")]
        public Task<TeacherWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id)
            => teachersAppService.GetWithNavigationPropertiesAsync(id);

        // 🔹 Öğretmen listesini getir (filtreli)
        [HttpGet]
        public Task<List<TeacherWithNavigationPropertiesDto>> GetListAsync([FromQuery] GetTeachersInput input)
            => teachersAppService.GetListAsync(input);

        // 🔹 Tek öğretmen getir
        [HttpGet("{id}")]
        public Task<TeacherDto> GetAsync(Guid id)
            => teachersAppService.GetAsync(id);

        // 🔹 Yeni öğretmen oluştur
        [HttpPost]
        [Authorize(Roles = "admin")]
        public Task<TeacherDto> CreateAsync([FromBody] TeacherCreateDto input)
            => teachersAppService.CreateAsync(input);

        // 🔹 Öğretmen güncelle
        [HttpPut("{id}")]
        [Authorize(Roles = "admin")]
        public Task<TeacherDto> UpdateAsync(Guid id, [FromBody] TeacherUpdateDto input)
            => teachersAppService.UpdateAsync(id, input);

        // 🔹 Öğretmen sil
        [HttpDelete("{id}")]
        [Authorize(Roles = "admin")]
        public Task DeleteAsync(Guid id)
            => teachersAppService.DeleteAsync(id);

        // 🔹 Lookup (dropdown için)
        [HttpGet("lookup")]
        public Task<List<LookupDto<Guid>>> GetTeacherLookupAsync()
            => teachersAppService.GetTeacherLookupAsync();

        
        // 🧩 EK ALANLAR (TeacherManager işlemleri)
       

        // 🔸 Ders durumunu değiştir
        [HttpPut("{teacherId}/courses/{courseId}/status")]
        public Task<SCourseDto> ChangeOwnCourseStatusAsync(Guid teacherId, Guid courseId, [FromQuery] CourseStatus newStatus)
            => teachersAppService.ChangeOwnCourseStatusAsync(teacherId, courseId, newStatus);

        // 🔸 Öğrenciyi derse ekle
        [HttpPost("{teacherId}/courses/{courseId}/students/{studentId}")]
        public Task<SStudentCourseDto> AddStudentToCourseAsync(Guid studentId, Guid courseId)
            => teachersAppService.AddStudentToCourseAsync(studentId, courseId);

        // 🔸 Öğrenciyi dersten çıkar
        [HttpDelete("{teacherId}/courses/{courseId}/students/{studentId}")]
        public Task RemoveStudentFromCourseAsync(Guid studentId, Guid courseId)
            => teachersAppService.RemoveStudentFromCourseAsync(studentId, courseId);

        // 🔸 Öğrenciye yorum ekle
        [HttpPost("students/{studentCourseId}/comments")]
        public Task<SCommentDto> AddCommentToStudentAsync(Guid studentCourseId, [FromBody] string content)
            => teachersAppService.AddCommentToStudentAsync(studentCourseId, content);

        // 🔸 Öğrenciye not ekle/güncelle
        [HttpPost("students/{studentCourseId}/grades")]
        public Task<SGradeDto> AddOrUpdateGradeAsync(Guid studentCourseId, [FromQuery] decimal value)
            => teachersAppService.AddOrUpdateGradeAsync(studentCourseId, value);

        // 🔸 Devamsızlık kaydı oluştur/güncelle
        [HttpPost("students/{studentId}/courses/{courseId}/attendance")]
        public Task<SAttendanceDto> RecordAttendanceAsync(Guid studentId, Guid courseId, [FromQuery] DateTime date, [FromQuery] bool isPresent)
            => teachersAppService.RecordAttendanceAsync(studentId, courseId, date, isPresent);
    }
}
