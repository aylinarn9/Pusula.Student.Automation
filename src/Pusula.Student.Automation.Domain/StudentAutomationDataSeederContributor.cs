using Pusula.Student.Automation.Courses;
using Pusula.Student.Automation.StudentCourses;
using Pusula.Student.Automation.Students;
using Pusula.Student.Automation.Teachers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Guids;
using Volo.Abp.Identity;

namespace Pusula.Student.Automation
{
    public class StudentAutomationDataSeederContributor(
           IdentityUserManager userManager,
           IdentityRoleManager roleManager,
           IGuidGenerator guidGenerator,
           ITeacherRepository teacherRepository,
           IStudentRepository studentRepository
       ) : IDataSeedContributor, ITransientDependency
    {
        public async Task SeedAsync(DataSeedContext context)
        {
            //rol tanımı 
            await EnsureRoleExistsAsync("Admin");
            await EnsureRoleExistsAsync("Teacher");
            await EnsureRoleExistsAsync("Student");

            // 
            await EnsureUserAsync("Admin", "User", "admin@system.com", "Admin123!", "Admin");

            // Öğretmen kullanıcı 
            var teacherUser = await EnsureUserAsync(
                name: "Ahmet",
                surname: "Demir",
                email: "ahmet.demir@example.com",
                password: "Password1!",
                roleName: "Teacher"
            );

            await TeacherEntityAsync(
                teacherUser,
                gender: "Male",
                phoneNumber: "+905551112233"
            );

           // Öğrenci kullanıcı + 
            var studentUser = await EnsureUserAsync(
                name: "Ali",
                surname: "Kılıç",
                email: "ali.kilic@example.com",
                password: "Password1!",
                roleName: "Student"
            );

            await StudentEntityAsync(
                studentUser,
                gender: "Male",
                phoneNumber: "+905558881122"
            );
        }
        //rol olusturma
        private async Task EnsureRoleExistsAsync(string roleName)
        {
            if (await roleManager.FindByNameAsync(roleName) == null)
            {
                var role = new IdentityRole(guidGenerator.Create(), roleName);
                await roleManager.CreateAsync(role);
            }
        }

       //user +rol 
        private async Task<IdentityUser> EnsureUserAsync(string name, string surname, string email, string password, string roleName)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user != null)
                return user;

           
            userManager.Options.Password.RequireDigit = false;
            userManager.Options.Password.RequireLowercase = false;
            userManager.Options.Password.RequireUppercase = false;
            userManager.Options.Password.RequireNonAlphanumeric = false;
            userManager.Options.Password.RequiredLength = 3;

            // Yeni kullanıcı oluştur
            user = new IdentityUser(guidGenerator.Create(), email, email)
            {
                Name = name,
                Surname = surname
                
            };

            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Kullanıcı oluşturulamadı: {email}. Hatalar: {errors}");
            }

            await userManager.AddToRoleAsync(user, roleName);

            return user;
        }



        private async Task TeacherEntityAsync(IdentityUser user, string gender, string phoneNumber)
        {
            var existing = await teacherRepository.FindAsync(x => x.UserId == user.Id);
            if (existing != null)
                return;

            var teacher = new Teacher(
                guidGenerator.Create(),
                user.Id,
                user.Name ?? "Teacher",
                user.Surname ?? "User",
                user.Email ?? $"{user.UserName}@example.com",
                gender,
                phoneNumber
            );

            await teacherRepository.InsertAsync(teacher, autoSave: true);
        }

        private async Task StudentEntityAsync(IdentityUser user, string gender, string phoneNumber)
        {
            var existing = await studentRepository.FindAsync(x => x.UserId == user.Id);
            if (existing != null)
                return;

            var student = new Ogrenci(
                guidGenerator.Create(),
                user.Id,
                user.Name ?? "Student",
                user.Surname ?? "User",
                user.Email ?? $"{user.UserName}@example.com",
                gender,
                phoneNumber
            );

            await studentRepository.InsertAsync(student, autoSave: true);
        }
    }
}
