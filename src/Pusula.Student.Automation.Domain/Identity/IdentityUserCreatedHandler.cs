using Microsoft.Extensions.Logging;
using Pusula.Student.Automation.Students;
using Pusula.Student.Automation.Teachers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Entities.Events;
using Volo.Abp.EventBus;
using Volo.Abp.Guids;
using Volo.Abp.Identity;

namespace Pusula.Student.Automation.Identity
{
    public class IdentityUserCreatedHandler :
            ILocalEventHandler<EntityCreatedEventData<IdentityUser>>,
            ILocalEventHandler<EntityDeletedEventData<IdentityUser>>,
            ITransientDependency
    {
        private readonly ITeacherRepository _teacherRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IGuidGenerator _guidGenerator;
        private readonly ILogger<IdentityUserCreatedHandler> _logger;
        private readonly IdentityUserManager _userManager;

        public IdentityUserCreatedHandler(
            ITeacherRepository teacherRepository,
            IStudentRepository studentRepository,
            IGuidGenerator guidGenerator,
            ILogger<IdentityUserCreatedHandler> logger,
            IdentityUserManager userManager)
        {
            _teacherRepository = teacherRepository;
            _studentRepository = studentRepository;
            _guidGenerator = guidGenerator;
            _logger = logger;
            _userManager = userManager;
        }

        // bu kısım admin IdentityUser yapısında degisiklik yaptığında onu student ve teacher a eklemek
        public async Task HandleEventAsync(EntityCreatedEventData<IdentityUser> eventData)
        {
            var user = eventData.Entity;
            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Contains("Teacher"))
            {
                var teacher = new Teacher(
                    _guidGenerator.Create(),
                    user.Id,
                    user.Name ?? "Teacher",
                    user.Surname ?? "User",
                    user.Email ?? "unknown@example.com",
                   "Unknown",
                    user.PhoneNumber ?? ""

                ); 

                await _teacherRepository.InsertAsync(teacher, autoSave: true);
                _logger.LogInformation($"Teacher entity created for user {user.Email}");
            }
            else if (roles.Contains("Student"))
            {
                var student = new Ogrenci(
                    _guidGenerator.Create(),
                    user.Id,
                    user.Name ?? "Student",
                    user.Surname ?? "User",
                    user.Email ?? "unknown@example.com",
                    "Unknown",
                    user.PhoneNumber ?? ""
                );

                await _studentRepository.InsertAsync(student, autoSave: true);
                _logger.LogInformation($"Student entity created for user {user.Email}");
            }
        }

        // 🔴 USER DELETED
       
        public async Task HandleEventAsync(EntityDeletedEventData<IdentityUser> eventData)
        {
            var user = eventData.Entity;
            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Contains("Teacher"))
            {
                var teacher = await _teacherRepository.FindAsync(x => x.UserId == user.Id);
                if (teacher != null)
                {
                    await _teacherRepository.DeleteAsync(teacher);
                    _logger.LogInformation($"❌ Teacher entity deleted for user {user.Email}");
                }
            }
            else if (roles.Contains("Student"))
            {
                var student = await _studentRepository.FindAsync(x => x.UserId == user.Id);
                if (student != null)
                {
                    await _studentRepository.DeleteAsync(student);
                    _logger.LogInformation($"❌ Student entity deleted for user {user.Email}");
                }
            }
        }
    }
}
