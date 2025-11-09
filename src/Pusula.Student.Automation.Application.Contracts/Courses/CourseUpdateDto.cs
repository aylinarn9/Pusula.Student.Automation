using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pusula.Student.Automation.Courses
{
    public class CourseUpdateDto
    {
        [Required]
        [StringLength(CourseConsts.MaxNameLength, MinimumLength = CourseConsts.MinNameLength)]
        public string Name { get; set; } = default!;

        [Range(CourseConsts.MinCreditValue, CourseConsts.MaxCreditValue)]
        public int Credit { get; set; }

        [Required]
        public Guid TeacherId { get; set; }

        [StringLength(CourseConsts.MaxCourseCodeLength)]
        public string? CourseCode { get; set; }

        public string? ConcurrencyStamp { get; set; } =null!;   

    }
}
