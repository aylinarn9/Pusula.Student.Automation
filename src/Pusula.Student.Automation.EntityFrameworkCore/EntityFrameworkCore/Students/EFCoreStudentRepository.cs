using Microsoft.EntityFrameworkCore;
using Pusula.Student.Automation.StudentCourses;
using Pusula.Student.Automation.Students;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.Domain.Repositories.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore;

namespace Pusula.Student.Automation.EntityFrameworkCore.Students
{
    public class EfCoreStudentRepository(
           IDbContextProvider<AutomationDbContext> dbContextProvider): EfCoreRepository<AutomationDbContext, Ogrenci, Guid>(dbContextProvider), IStudentRepository
    {

        public async Task<List<Ogrenci>> GetListAsync(string? filterText = null,string? name = null,string? surname = null,string? email = null,string? gender = null,string? phoneNumber = null,CancellationToken cancellationToken = default)
        {
            var query = ApplyFilter(await GetQueryableAsync(), filterText, name, surname, email, gender, phoneNumber);
            return await query.ToListAsync(cancellationToken);
        }

        public async Task<List<StudentWithNavigationProperties>> GetListWithNavigationPropertiesAsync(string? filterText = null,string? name = null,string? surname = null,string? email = null,string? gender = null,string? phoneNumber = null,CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationProperties();
            query = ApplyFilter(query, filterText, name, surname, email, gender, phoneNumber);
            return await query.ToListAsync(cancellationToken);
        }


        public async Task<StudentWithNavigationProperties> GetWithNavigationPropertiesAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var query = await GetQueryForNavigationProperties();
            return await query.FirstOrDefaultAsync(x => x.Student.Id == id, cancellationToken);
        }


        public async Task DeleteAllAsync(string? filterText = null, string? name = null, string? surname = null, string? email = null, string? gender = null, string? phoneNumber = null, CancellationToken cancellationToken = default)
        {
            var query = ApplyFilter(await GetQueryableAsync(), filterText, name, surname, email, gender, phoneNumber);
            var ids = await query.Select(x => x.Id).ToListAsync(cancellationToken);
            await DeleteManyAsync(ids, cancellationToken: cancellationToken);
        }


        protected virtual IQueryable<Ogrenci> ApplyFilter(
           IQueryable<Ogrenci> query,
            string? filterText = null,
            string? name = null,
            string? surname = null,
            string? email = null,
            string? gender = null,
            string? phoneNumber = null)
        {
            return query
                .WhereIf(!string.IsNullOrWhiteSpace(filterText),x => x.Name.Contains(filterText!) ||x.Surname.Contains(filterText!) ||(x.Email != null && x.Email.Contains(filterText!)) || (x.PhoneNumber != null && x.PhoneNumber.Contains(filterText!)))
                .WhereIf(!string.IsNullOrWhiteSpace(name), x => x.Name.Contains(name!))
                .WhereIf(!string.IsNullOrWhiteSpace(surname), x => x.Surname.Contains(surname!))
                .WhereIf(!string.IsNullOrWhiteSpace(email), x => x.Email!.Contains(email!))
                .WhereIf(!string.IsNullOrWhiteSpace(gender), x => x.Gender == gender)
                .WhereIf(!string.IsNullOrWhiteSpace(phoneNumber), x => x.PhoneNumber!.Contains(phoneNumber!));
        }


        //burda degisiklik yaptım
        protected virtual async Task<IQueryable<StudentWithNavigationProperties>> GetQueryForNavigationProperties()
        {
            var dbContext = await GetDbContextAsync();

            var studentCourses = dbContext.Set<StudentCourse>()
                .Include(sc => sc.Course)
                    .ThenInclude(c => c.Teacher)
                .Include(sc => sc.Grades)
                .Include(sc => sc.Comments)
                .Include(sc => sc.Attendances);

            return dbContext.Students
                .Select(student => new StudentWithNavigationProperties
                {
                    Student = student,
                    StudentCourses = studentCourses
                        .Where(sc => sc.StudentId == student.Id)
                        .ToList()
                });
        }



        protected virtual IQueryable<StudentWithNavigationProperties> ApplyFilter(
            IQueryable<StudentWithNavigationProperties> query,
            string? filterText = null,
            string? name = null,
            string? surname = null,
            string? email = null,
            string? gender = null,
            string? phoneNumber = null)
        {
            return query
                .WhereIf(!string.IsNullOrWhiteSpace(filterText), e => e.Student.Name.Contains(filterText!) || e.Student.Surname.Contains(filterText!) ||(e.Student.Email != null && e.Student.Email.Contains(filterText!)) ||(e.Student.PhoneNumber != null && e.Student.PhoneNumber.Contains(filterText!)))
                .WhereIf(!string.IsNullOrWhiteSpace(name), e => e.Student.Name.Contains(name!))
                .WhereIf(!string.IsNullOrWhiteSpace(surname), e => e.Student.Surname.Contains(surname!))
                .WhereIf(!string.IsNullOrWhiteSpace(email), e => e.Student.Email!.Contains(email!))
                .WhereIf(!string.IsNullOrWhiteSpace(gender), e => e.Student.Gender == gender)
                .WhereIf(!string.IsNullOrWhiteSpace(phoneNumber), e => e.Student.PhoneNumber!.Contains(phoneNumber!));
        }
    }
}
