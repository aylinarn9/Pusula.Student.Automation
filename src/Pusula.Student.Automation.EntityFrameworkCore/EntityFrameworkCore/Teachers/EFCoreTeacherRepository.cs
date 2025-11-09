using Microsoft.EntityFrameworkCore;
using Pusula.Student.Automation.Courses;
using Pusula.Student.Automation.Teachers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Pusula.Student.Automation.EntityFrameworkCore.Teachers
{
    public class EfCoreTeacherRepository(IDbContextProvider<AutomationDbContext> dbContextProvider): EfCoreRepository<AutomationDbContext, Teacher, Guid>(dbContextProvider), ITeacherRepository
    {

        public async Task<List<Teacher>> GetListAsync(
            string? filterText = null,
            string? name = null,
            string? surname = null,
            string? email = null,
            string? gender = null,
            string? phoneNumber = null,
            CancellationToken cancellationToken = default)
        {
            var query = ApplyFilter(await GetQueryableAsync(), filterText, name, surname, email, gender, phoneNumber);
            return await query.ToListAsync(cancellationToken);
        }


        public async Task<List<TeacherWithNavigationProperties>> GetListWithNavigationPropertiesAsync(
            string? filterText = null,
            string? name = null,
            string? surname = null,
            string? email = null,
            string? gender = null,
            string? phoneNumber = null,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationProperties();
            query = ApplyFilter(query, filterText, name, surname, email, gender, phoneNumber);
            return await query.ToListAsync(cancellationToken);
        }


        public async Task<TeacherWithNavigationProperties> GetWithNavigationPropertiesAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationProperties();
            return await query.FirstOrDefaultAsync(x => x.Teacher.Id == id, cancellationToken);
        }

        public async Task DeleteAllAsync(
            string? filterText = null,
            string? name = null,
            string? surname = null,
            string? email = null,
            string? gender = null,
            string? phoneNumber = null,
            CancellationToken cancellationToken = default)
        {
            var query = ApplyFilter(await GetQueryableAsync(), filterText, name, surname, email, gender, phoneNumber);
            var ids = await query.Select(x => x.Id).ToListAsync(cancellationToken);
            await DeleteManyAsync(ids, cancellationToken: cancellationToken);
        }


        protected virtual IQueryable<Teacher> ApplyFilter(
            IQueryable<Teacher> query,
            string? filterText = null,
            string? name = null,
            string? surname = null,
            string? email = null,
            string? gender = null,
            string? phoneNumber = null)
        {
            return query
                .WhereIf(!string.IsNullOrWhiteSpace(filterText), x => x.Name.Contains(filterText!) || x.Surname.Contains(filterText!) ||(x.Email != null && x.Email.Contains(filterText!)) ||(x.PhoneNumber != null && x.PhoneNumber.Contains(filterText!)))
                .WhereIf(!string.IsNullOrWhiteSpace(name), x => x.Name.Contains(name!))
                .WhereIf(!string.IsNullOrWhiteSpace(surname), x => x.Surname.Contains(surname!))
                .WhereIf(!string.IsNullOrWhiteSpace(email), x => x.Email!.Contains(email!))
                .WhereIf(!string.IsNullOrWhiteSpace(gender), x => x.Gender == gender)
                .WhereIf(!string.IsNullOrWhiteSpace(phoneNumber), x => x.PhoneNumber!.Contains(phoneNumber!));
        }

        protected virtual async Task<IQueryable<TeacherWithNavigationProperties>> GetQueryForNavigationProperties()
        {
            var dbContext = await GetDbContextAsync();

            // Öğretmen ile ilişkili dersleri (Course) dahil eder
            return
                from teacher in dbContext.Teachers
                select new TeacherWithNavigationProperties
                {
                    Teacher = teacher,
                    Courses = dbContext.Set<Course>()
                        .Include(c => c.StudentCourses) // ✅ Course → StudentCourse ilişkisini dahil eder
                            .ThenInclude(sc => sc.Student) // ✅ StudentCourse → Student ilişkisini dahil eder
                        .Where(c => c.TeacherId == teacher.Id)
                        .ToList()
                };
        }


        protected virtual IQueryable<TeacherWithNavigationProperties> ApplyFilter(
            IQueryable<TeacherWithNavigationProperties> query,
            string? filterText = null,
            string? name = null,
            string? surname = null,
            string? email = null,
            string? gender = null,
            string? phoneNumber = null)
        {
            return query
                .WhereIf(!string.IsNullOrWhiteSpace(filterText),e => e.Teacher.Name.Contains(filterText!) ||e.Teacher.Surname.Contains(filterText!) ||(e.Teacher.Email != null && e.Teacher.Email.Contains(filterText!)) || (e.Teacher.PhoneNumber != null && e.Teacher.PhoneNumber.Contains(filterText!)))
                .WhereIf(!string.IsNullOrWhiteSpace(name), e => e.Teacher.Name.Contains(name!))
                .WhereIf(!string.IsNullOrWhiteSpace(surname), e => e.Teacher.Surname.Contains(surname!))
                .WhereIf(!string.IsNullOrWhiteSpace(email), e => e.Teacher.Email!.Contains(email!))
                .WhereIf(!string.IsNullOrWhiteSpace(gender), e => e.Teacher.Gender == gender)
                .WhereIf(!string.IsNullOrWhiteSpace(phoneNumber), e => e.Teacher.PhoneNumber!.Contains(phoneNumber!));
        }

        /* public async Task<TeacherWithNavigationProperties?> FindByUserIdWithNavigationAsync(Guid userId)
        {
            var dbSet = await GetDbSetAsync();

            var teacher = await dbSet
                .Include(t => t.Courses)
                .FirstOrDefaultAsync(t => t.UserId == userId);

            if (teacher == null)
                return null;

            return new TeacherWithNavigationProperties
            {
                Teacher = teacher,
                Courses = teacher.Courses.ToList()
            };    


        }*/
    }
}
