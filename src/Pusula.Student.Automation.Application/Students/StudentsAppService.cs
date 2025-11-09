using AutoMapper.Internal.Mappers;
using Microsoft.AspNetCore.Authorization;
using Pusula.Student.Automation.Attendances;
using Pusula.Student.Automation.Grades;
using Pusula.Student.Automation.Shared;
using Pusula.Student.Automation.Teachers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Users;

namespace Pusula.Student.Automation.Students
{
    [RemoteService(false)]
    [Authorize(Roles = "admin,Teacher,Student")] 
    public class StudentsAppService(IStudentRepository studentRepository, IGradeRepository gradeRepository, IAttendanceRepository attendanceRepository,StudentManager studentManager) : ApplicationService, IStudentsAppService
    {
        // 🔹 Belirli öğrenciyi navigation property’lerle getir
        /* public virtual async Task<StudentWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id)
         {
             var entity = await studentRepository.GetWithNavigationPropertiesAsync(id);
             return ObjectMapper.Map<StudentWithNavigationProperties, StudentWithNavigationPropertiesDto>(entity);
         }*/


        public virtual async Task<StudentWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id)
        {
            var entity = await studentRepository.GetWithNavigationPropertiesAsync(id);
            var dto = ObjectMapper.Map<StudentWithNavigationProperties, StudentWithNavigationPropertiesDto>(entity);

            var scIds = entity.StudentCourses.Select(sc => sc.Id).ToList();

            var grades = await gradeRepository.GetListByStudentCourseIdsAsync(scIds);
            dto.Grades = ObjectMapper.Map<List<Grade>, List<SGradeDto>>(grades);

            var atts = await attendanceRepository.GetListByStudentCourseIdsAsync(scIds);
            dto.Attendances = ObjectMapper.Map<List<Attendance>, List<SAttendanceDto>>(atts);

            return dto;
        }

        // 🔹 Filtreye göre öğrenci listesini getir (Admin veya Teacher)
        public virtual async Task<List<StudentWithNavigationPropertiesDto>> GetListAsync(GetStudentsInput input)
        {
            var items = await studentRepository.GetListWithNavigationPropertiesAsync(
                input.FilterText,
                input.Name,
                input.Surname,
                input.Email,
                input.Gender,
                input.PhoneNumber
            );

            return ObjectMapper.Map<List<StudentWithNavigationProperties>, List<StudentWithNavigationPropertiesDto>>(items);
        }

        // 🔹 Tekil öğrenci bilgisi getir
        public virtual async Task<StudentDto> GetAsync(Guid id)
        {
            var student = await studentRepository.GetAsync(id);
            return ObjectMapper.Map<Ogrenci, StudentDto>(student);
        }

        // 🔹 Yeni öğrenci oluştur
        public virtual async Task<StudentDto> CreateAsync(StudentCreateDto input)
        {
            var student = await studentManager.CreateAsync(
                input.UserId,
                input.Name,
                input.Surname,
                input.Email,
                input.Gender,
                input.PhoneNumber
            );

            return ObjectMapper.Map<Ogrenci, StudentDto>(student);
        }

        // 🔹 Öğrenci güncelle
        public virtual async Task<StudentDto> UpdateAsync(Guid id, StudentUpdateDto input)
        {
            var student = await studentRepository.GetAsync(id);
            if (student == null)
                throw new BusinessException("S-10001", "Student not found.");

            await studentManager.UpdateAsync(
                id,
                input.Name,
                input.Surname,
                input.Email,
                input.Gender,
                input.PhoneNumber,
                input.ConcurrencyStamp
            );

            return ObjectMapper.Map<Ogrenci, StudentDto>(student);
        }

        // 🔹 Öğrenci sil
        public virtual async Task DeleteAsync(Guid id)
        {
            await studentRepository.DeleteAsync(id);
        }

        // 🔹 Lookup için basit öğrenci listesi
        public virtual async Task<List<LookupDto<Guid>>> GetStudentLookupAsync()
        {
            var students = await studentRepository.GetListAsync();
            return ObjectMapper.Map<List<Ogrenci>, List<LookupDto<Guid>>>(students);
        }
    }
}
