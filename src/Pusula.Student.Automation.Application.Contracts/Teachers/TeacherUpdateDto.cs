using Pusula.Student.Automation.Students;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities;

namespace Pusula.Student.Automation.Teachers
{
    public class TeacherUpdateDto :IHasConcurrencyStamp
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

        public string? ConcurrencyStamp { get; set; }
    }
}
