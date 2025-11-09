using Pusula.Student.Automation.Students;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pusula.Student.Automation.Teachers
{
    public class TeacherCreateDto
    {
        [Required]
        [StringLength(StudentConsts.MaxNameLength, MinimumLength = StudentConsts.MinNameLength)]
        public string Name { get; set; } = default!;

        [Required]
        [StringLength(StudentConsts.MaxSurnameLength, MinimumLength = StudentConsts.MinSurnameLength)]
        public string Surname { get; set; } = default!;

        [StringLength(StudentConsts.MaxEmailLength)]
        public string? Email { get; set; }

        [StringLength(StudentConsts.MaxGenderLength)]
        public string? Gender { get; set; }

        [StringLength(StudentConsts.MaxPhoneNumberLength)]
        public string? PhoneNumber { get; set; }

        [Required]
        public Guid UserId { get; set; }

    }
}
