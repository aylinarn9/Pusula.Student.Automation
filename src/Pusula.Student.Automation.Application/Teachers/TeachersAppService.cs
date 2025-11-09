using AutoMapper.Internal.Mappers;
using Microsoft.AspNetCore.Authorization;
using Pusula.Student.Automation.Attendances;
using Pusula.Student.Automation.Comments;
using Pusula.Student.Automation.Courses;
using Pusula.Student.Automation.Grades;
using Pusula.Student.Automation.Shared;
using Pusula.Student.Automation.StudentCourses;
using Pusula.Student.Automation.Students;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.ObjectMapping;

namespace Pusula.Student.Automation.Teachers
{
    [RemoteService(false)]
    [Authorize(Roles = "admin,Teacher")]
    public class TeachersAppService(
          ITeacherRepository teacherRepository,
          TeacherManager teacherManager
      ) : ApplicationService, ITeachersAppService
    {
        //Belirli öğretmeni navigation property’leriyle getir
        public virtual async Task<TeacherWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id)
        {
            var entity = await teacherRepository.GetWithNavigationPropertiesAsync(id);
            return ObjectMapper.Map<TeacherWithNavigationProperties, TeacherWithNavigationPropertiesDto>(entity);
        }

        // ogretmen listesini ve iliskilerin toplu alır 
        public virtual async Task<List<TeacherWithNavigationPropertiesDto>> GetListAsync(GetTeachersInput input)
        {
            var items = await teacherRepository.GetListWithNavigationPropertiesAsync(
                input.FilterText,
                input.Name,
                input.Surname,
                input.Email,
                input.Gender,
                input.PhoneNumber
            );

            return ObjectMapper.Map<List<TeacherWithNavigationProperties>, List<TeacherWithNavigationPropertiesDto>>(items);
        }

        // 🔹 Tekil öğretmen bilgisi getir
        public virtual async Task<TeacherDto> GetAsync(Guid id)
        {
            var teacher = await teacherRepository.GetAsync(id);
            return ObjectMapper.Map<Teacher, TeacherDto>(teacher);
        }

        // 🔹 Yeni öğretmen oluştur
        public virtual async Task<TeacherDto> CreateAsync(TeacherCreateDto input)
        {
            var teacher = await teacherManager.CreateAsync(
                input.UserId,
                input.Name,
                input.Surname,
                input.Email,
                input.Gender,
                input.PhoneNumber
            );

            return ObjectMapper.Map<Teacher, TeacherDto>(teacher);
        }

        // 🔹 Öğretmen güncelle
        public virtual async Task<TeacherDto> UpdateAsync(Guid id, TeacherUpdateDto input)
        {
            var teacher = await teacherRepository.GetAsync(id);
            if (teacher == null)
                throw new BusinessException("T-10001", "Teacher not found.");

            await teacherManager.UpdateAsync(
                id,
                input.Name,
                input.Surname,
                input.Email,
                input.Gender,
                input.PhoneNumber,
                input.ConcurrencyStamp
            );

            return ObjectMapper.Map<Teacher, TeacherDto>(teacher);
        }

        // 🔹 Öğretmen sil
        public virtual async Task DeleteAsync(Guid id)
        {
            await teacherRepository.DeleteAsync(id);
        }

        // 🔹 Lookup için basit öğretmen listesi
        public virtual async Task<List<LookupDto<Guid>>> GetTeacherLookupAsync()
        {
            var teachers = await teacherRepository.GetListAsync();
            return ObjectMapper.Map<List<Teacher>, List<LookupDto<Guid>>>(teachers);
        }


        //EK KISIM

        // 🔸 Ders durumunu değiştir
        public virtual async Task<SCourseDto> ChangeOwnCourseStatusAsync(Guid teacherId, Guid courseId, CourseStatus newStatus)
        {
            var course = await teacherManager.ChangeOwnCourseStatusAsync(teacherId, courseId, newStatus);
            return ObjectMapper.Map<Course, SCourseDto>(course);
        }

        // 🔸 Öğrenciyi derse ekle
        public virtual async Task<SStudentCourseDto> AddStudentToCourseAsync(Guid studentId, Guid courseId)
        {
            var sc = await teacherManager.AddStudentToCourseAsync(studentId, courseId);
            return ObjectMapper.Map<StudentCourse, SStudentCourseDto>(sc);
        }

        // 🔸 Öğrenciyi dersten çıkar
        public virtual async Task RemoveStudentFromCourseAsync(Guid studentId, Guid courseId)
        {
            await teacherManager.RemoveStudentFromCourseAsync(studentId, courseId);
        }

        // 🔸 Öğrenciye yorum ekle
        public virtual async Task<SCommentDto> AddCommentToStudentAsync(Guid studentCourseId, string content)
        {
            var comment = await teacherManager.AddCommentToStudentAsync(studentCourseId, content);
            return ObjectMapper.Map<Comment, SCommentDto>(comment);
        }

        // 🔸 Öğrenciye not ekle veya güncelle
        public virtual async Task<SGradeDto> AddOrUpdateGradeAsync(Guid studentCourseId, decimal value)
        {
            var grade = await teacherManager.AddOrUpdateGradeAsync(studentCourseId, value);
            return ObjectMapper.Map<Grade, SGradeDto>(grade);
        }

        // 🔸 Devamsızlık kaydı oluştur veya güncelle
        public virtual async Task<SAttendanceDto> RecordAttendanceAsync(Guid studentId, Guid courseId, DateTime date, bool isPresent)
        {
            var attendance = await teacherManager.RecordAttendanceAsync(studentId, courseId, date, isPresent);
            return ObjectMapper.Map<Attendance, SAttendanceDto>(attendance);
        }

    }
}
