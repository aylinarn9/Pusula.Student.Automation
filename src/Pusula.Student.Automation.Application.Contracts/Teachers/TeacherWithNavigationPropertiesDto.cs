using Pusula.Student.Automation.Courses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pusula.Student.Automation.Teachers
{
    public class TeacherWithNavigationPropertiesDto
    {
        public TeacherDto Teacher { get; set; } = null!;
        public List<CourseDto> Courses { get; set; } = new();
    }
}
