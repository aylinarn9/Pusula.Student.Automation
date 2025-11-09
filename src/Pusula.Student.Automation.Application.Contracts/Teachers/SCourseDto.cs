using Pusula.Student.Automation.Courses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pusula.Student.Automation.Teachers
{
    public class SCourseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string? CourseCode { get; set; }
        public int Credit { get; set; }
        public Guid TeacherId { get; set; }
        public CourseStatus Status { get; set; }
    }
}
