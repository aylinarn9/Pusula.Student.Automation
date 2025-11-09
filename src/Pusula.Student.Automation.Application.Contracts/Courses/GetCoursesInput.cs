using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pusula.Student.Automation.Courses
{
    public class GetCoursesInput
    {
        public string? FilterText { get; set; }
        public string? Name { get; set; }
        public string? CourseCode { get; set; }
        public int? Credit { get; set; }
        public Guid? TeacherId { get; set; }
        public CourseStatus? Status { get; set; }
    }
}
