using Pusula.Student.Automation.Students;
using Pusula.Student.Automation.Teachers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Identity;

namespace Pusula.Student.Automation.Identity
{
    public class UserDomainSyncService : ITransientDependency
    {
        private readonly ITeacherRepository _teacherRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IdentityUserManager _userManager;

        public UserDomainSyncService(
            ITeacherRepository teacherRepository,
            IStudentRepository studentRepository,
            IdentityUserManager userManager)
        {
            _teacherRepository = teacherRepository;
            _studentRepository = studentRepository;
            _userManager = userManager;
        }

        public async Task SyncUserToDomainAsync(IdentityUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Contains("Teacher"))
            {
                var teacher = await _teacherRepository.FindAsync(x => x.UserId == user.Id);
                if (teacher != null)
                {
                    teacher.SetName(user.Name);
                    teacher.SetSurname(user.Surname);
                    teacher.SetEmail(user.Email);
                    teacher.SetPhoneNumber(user.PhoneNumber ?? "");
                    await _teacherRepository.UpdateAsync(teacher, autoSave: true);
                }
            }
            else if (roles.Contains("Student"))
            {
                var student = await _studentRepository.FindAsync(x => x.UserId == user.Id);
                if (student != null)
                {
                    student.SetName(user.Name);
                    student.SetSurname(user.Surname);
                    student.SetEmail(user.Email);
                    student.SetPhoneNumber(user.PhoneNumber ?? "");
                    await _studentRepository.UpdateAsync(student, autoSave: true);
                }
            }
        }
    }
}
