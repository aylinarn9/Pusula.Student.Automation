using Pusula.Student.Automation.Courses;
using Pusula.Student.Automation.Shared;
using Pusula.Student.Automation.Students;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Pusula.Student.Automation.Teachers
{
    public interface ITeachersAppService : IApplicationService
    {

        Task<TeacherWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id);


        Task<List<TeacherWithNavigationPropertiesDto>> GetListAsync(GetTeachersInput input);


        Task<TeacherDto> GetAsync(Guid id);


        Task<TeacherDto> CreateAsync(TeacherCreateDto input);

        Task<TeacherDto> UpdateAsync(Guid id, TeacherUpdateDto input);

        Task DeleteAsync(Guid id);

        Task<List<LookupDto<Guid>>> GetTeacherLookupAsync();

        // teacher bazında islemler 

        // öğretmen ders durumunu günceller oki
        Task<SCourseDto> ChangeOwnCourseStatusAsync(Guid teacherId, Guid courseId, CourseStatus newStatus);

        // Öğrenciyi derse ekleme 
        Task<SStudentCourseDto> AddStudentToCourseAsync(Guid studentId, Guid courseId);
        //  silme 
        Task RemoveStudentFromCourseAsync(Guid studentId, Guid courseId);

        // Öğrenciye yorum ekleme
        Task<SCommentDto> AddCommentToStudentAsync(Guid studentCourseId, string content);

        // Öğrenciye not ekleme veya güncelleme
        Task<SGradeDto> AddOrUpdateGradeAsync(Guid studentCourseId, decimal value);

        // Devamsızlık kaydı ekleme veya güncelleme
        Task<SAttendanceDto> RecordAttendanceAsync(Guid studentId, Guid courseId, DateTime date, bool isPresent);

    }
}
