using Pusula.Student.Automation.Courses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pusula.Student.Automation.Teachers
{
    public class TeacherWithNavigationProperties
    {
        public Teacher Teacher { get; set; } = null!;
        public List<Course> Courses { get; set; } = new();
    }
}
