using Microsoft.AspNetCore.Authorization;
using Pusula.Student.Automation.Shared;
using Pusula.Student.Automation.Teachers;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Services;

namespace Pusula.Student.Automation.Courses
{
    [RemoteService(false)]
    [Authorize(Roles = "admin,Student")]
    public class CoursesAppService(
        ICourseRepository courseRepository,
        CourseManager courseManager,
        ITeacherRepository teacherRepository
    ) : ApplicationService, ICoursesAppService
    {
        // Belirli dersi (navigasyon property’leriyle) getir
        public virtual async Task<CourseWithNavigationPropertiesDto> GetWithNavigationPropertiesAsync(Guid id)
        {
            var entity = await courseRepository.GetWithNavigationPropertiesAsync(id);
            return ObjectMapper.Map<CourseWithNavigationProperties, CourseWithNavigationPropertiesDto>(entity);
        }

        // Filtreye göre ders listesi getir 
        public virtual async Task<List<CourseWithNavigationPropertiesDto>> GetListAsync(GetCoursesInput input)
        {
            var items = await courseRepository.GetListAsync(
                input.FilterText,
                input.Name,
                input.CourseCode,
                input.Credit,
                input.TeacherId,
                input.Status
            );

            var dtoList = new List<CourseWithNavigationPropertiesDto>();

            foreach (var course in items)
            {
                var teacher = await teacherRepository.GetAsync(course.TeacherId);
                dtoList.Add(new CourseWithNavigationPropertiesDto
                {
                    Course = ObjectMapper.Map<Course, CourseDto>(course),
                    Teacher = ObjectMapper.Map<Teacher, TeacherDto>(teacher)
                });
            }

            return dtoList;
        }

        // Tekil dersi getir
        public virtual async Task<CourseDto> GetAsync(Guid id)
        {
            var course = await courseRepository.GetAsync(id);
            return ObjectMapper.Map<Course, CourseDto>(course);
        }

        //  Yeni ders oluştur
        public virtual async Task<CourseDto> CreateAsync(CourseCreateDto input)
        {
            var course = await courseManager.CreateAsync(
                input.Name,
                input.Credit,
                input.TeacherId,
                input.CourseCode
            );

            return ObjectMapper.Map<Course, CourseDto>(course);
        }

        //  Güncelleme işlemi
        public virtual async Task<CourseDto> UpdateAsync(Guid id, CourseUpdateDto input)
        {
            var course = await courseRepository.GetAsync(id);
            if (course == null)
                throw new BusinessException("C-10001", "Course not found.");

            course.SetName(input.Name);
            course.SetCredit(input.Credit);
            course.SetCourseCode(input.CourseCode);
            course.SetTeacherId(input.TeacherId);

            await courseRepository.UpdateAsync(course, autoSave: true);
            return ObjectMapper.Map<Course, CourseDto>(course);
        }

        // Silme işlemi
        public virtual async Task DeleteAsync(Guid id)
        {
            await courseRepository.DeleteAsync(id);
        }

        // 🔹 Öğretmen dropdown listesi için lookup
        public virtual async Task<List<LookupDto<Guid>>> GetTeacherLookupAsync()
        {
            var teachers = await teacherRepository.GetListAsync();
            return ObjectMapper.Map<List<Teacher>, List<LookupDto<Guid>>>(teachers);
        }
    }
}
