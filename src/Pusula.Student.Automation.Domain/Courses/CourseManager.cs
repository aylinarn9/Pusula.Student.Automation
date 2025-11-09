using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Services;
using Volo.Abp.Guids;

namespace Pusula.Student.Automation.Courses
{
    public class CourseManager : DomainService
    {
        private readonly ICourseRepository _courseRepository;

        public CourseManager(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        public async Task<Course> CreateAsync(string name, int credit, Guid teacherId, string? courseCode = null)
        {
            CheckValidate(name, credit, courseCode, teacherId);

            var course = new Course(GuidGenerator.Create(), name, credit, teacherId, courseCode);
            await _courseRepository.InsertAsync(course, autoSave: true);
            return course;
        }

        public async Task<Course> UpdateStatusAsync(Guid courseId, CourseStatus newStatus)
        {
            var course = await _courseRepository.GetAsync(courseId);
            if (course == null)
                throw new BusinessException("C-10001", "Course not found.");

            course.UpdateStatus(newStatus);
            await _courseRepository.UpdateAsync(course, autoSave: true);
            return course;
        }

        private static void CheckValidate(string name, int credit, string? code, Guid teacherId)
        {
            Check.NotNull(name, nameof(name));
            Check.Length(name, nameof(name), CourseConsts.MaxNameLength, CourseConsts.MinNameLength);
            Check.Range(credit, nameof(credit), CourseConsts.MinCreditValue, CourseConsts.MaxCreditValue);
            if (!string.IsNullOrWhiteSpace(code))
                Check.Length(code, nameof(code), CourseConsts.MaxCourseCodeLength);
            Check.NotNull(teacherId, nameof(teacherId));
        }
    }
}
