using Pusula.Student.Automation.Teachers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pusula.Student.Automation.Courses
{
    public class CourseWithNavigationPropertiesDto
    {
        public CourseDto Course { get; set; } = default!;
        public TeacherDto Teacher { get; set; } = default!;
    }
}
