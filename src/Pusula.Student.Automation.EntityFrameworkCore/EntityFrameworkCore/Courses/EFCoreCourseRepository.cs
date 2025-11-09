using Microsoft.EntityFrameworkCore;
using Pusula.Student.Automation.Courses;
using Pusula.Student.Automation.StudentCourses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Pusula.Student.Automation.EntityFrameworkCore.Courses
{
    public class EfCoreCourseRepository(IDbContextProvider<AutomationDbContext> dbContextProvider): EfCoreRepository<AutomationDbContext, Course, Guid>(dbContextProvider),ICourseRepository
    {

        public async Task<List<Course>> GetListAsync(
            string? filterText = null,
            string? name = null,
            string? courseCode = null,
            int? credit = null,
            Guid? teacherId = null,
            CourseStatus? status = null,
            CancellationToken cancellationToken = default)
        {
            var query = ApplyFilter(await GetQueryableAsync(), filterText, name, courseCode, credit, teacherId, status);
            return await query.ToListAsync(cancellationToken);
        }


        public async Task<CourseWithNavigationProperties> GetWithNavigationPropertiesAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationProperties();
            return await query.FirstOrDefaultAsync(x => x.Course.Id == id, cancellationToken);
        }

 
        public async Task DeleteAllAsync(
            string? filterText = null,
            string? name = null,
            string? courseCode = null,
            int? credit = null,
            Guid? teacherId = null,
            CourseStatus? status = null,
            CancellationToken cancellationToken = default)
        {
            var query = ApplyFilter(await GetQueryableAsync(), filterText, name, courseCode, credit, teacherId, status);
            var ids = await query.Select(x => x.Id).ToListAsync(cancellationToken);
            await DeleteManyAsync(ids, cancellationToken: cancellationToken);
        }


        protected virtual IQueryable<Course> ApplyFilter(
            IQueryable<Course> query,
            string? filterText = null,
            string? name = null,
            string? courseCode = null,
            int? credit = null,
            Guid? teacherId = null,
            CourseStatus? status = null)
        {
            return query
                .WhereIf(!string.IsNullOrWhiteSpace(filterText),
                    x => x.Name.Contains(filterText!) ||
                         (x.CourseCode != null && x.CourseCode.Contains(filterText!)))
                .WhereIf(!string.IsNullOrWhiteSpace(name), x => x.Name.Contains(name!))
                .WhereIf(!string.IsNullOrWhiteSpace(courseCode), x => x.CourseCode!.Contains(courseCode!))
                .WhereIf(credit.HasValue, x => x.Credit == credit.Value)
                .WhereIf(teacherId.HasValue, x => x.TeacherId == teacherId)
                .WhereIf(status.HasValue, x => x.Status == status);
        }


        protected virtual async Task<IQueryable<CourseWithNavigationProperties>> GetQueryForNavigationProperties()
        {
            var dbContext = await GetDbContextAsync();

            return
                from course in dbContext.Courses
                join teacher in dbContext.Teachers on course.TeacherId equals teacher.Id
                select new CourseWithNavigationProperties
                {
                    Course = course,
                    Teacher = teacher,
                    StudentCourses = dbContext.Set<StudentCourse>()
                        .Include(sc => sc.Student)
                        .Where(sc => sc.CourseId == course.Id)
                        .ToList()
                };
        }
    }
}
