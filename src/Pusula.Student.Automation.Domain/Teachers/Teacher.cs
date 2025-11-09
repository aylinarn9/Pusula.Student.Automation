using Pusula.Student.Automation.Courses;
using Pusula.Student.Automation.Students;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Identity;

namespace Pusula.Student.Automation.Teachers
{
    public sealed class Teacher : FullAuditedAggregateRoot<Guid>
    {
        public Guid UserId { get; private set; }
        public IdentityUser User { get; private set; } = null!;

        [NotNull] public string Name { get; private set; }
        [NotNull] public string Surname { get; private set; }
        public string? Email { get; private set; }
        public string? Gender { get; private set; }
        public string? PhoneNumber { get; private set; }

        public ICollection<Course> Courses { get; private set; } = new List<Course>();

        private Teacher()
        {
            Name = string.Empty;
            Surname = string.Empty;
        }

        public Teacher(Guid id, Guid userId, string name, string surname, string? email = null, string? gender = null, string? phoneNumber = null) : base(id)
        {
            SetUserId(userId);
            SetName(name);
            SetSurname(surname);
            SetEmail(email);
            SetGender(gender);
            SetPhoneNumber(phoneNumber);
        }

        public void SetUserId(Guid userId)
        {
            Check.NotNull(userId, nameof(userId));
            UserId = userId;
        }

        public void SetName(string name)
        {
            Check.NotNull(name, nameof(name));
            Check.Length(name, nameof(name), TeacherConsts.MaxNameLength, TeacherConsts.MinNameLength);
            Name = name;
        }

        public void SetSurname(string surname)
        {
            Check.NotNull(surname, nameof(surname));
            Check.Length(surname, nameof(surname), TeacherConsts.MaxSurnameLength, TeacherConsts.MinSurnameLength);
            Surname = surname;
        }

        public void SetEmail(string? email)
        {

            Check.Length(email, nameof(email), TeacherConsts.MaxEmailLength);
            Email = email;
        }

        public void SetGender(string? gender)
        {

            Check.Length(gender, nameof(gender), TeacherConsts.MaxGenderLength);
            Gender = gender;
        }

        public void SetPhoneNumber(string? phoneNumber)
        {

            Check.Length(phoneNumber, nameof(phoneNumber), TeacherConsts.MaxPhoneNumberLength);
            PhoneNumber = phoneNumber;
        }
    }
}
