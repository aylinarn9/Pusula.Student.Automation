using Pusula.Student.Automation.StudentCourses;
using Pusula.Student.Automation.Teachers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pusula.Student.Automation.Courses
{
    public class CourseWithNavigationProperties
    {
        public Course Course { get; set; } = null!;
        public Teacher Teacher { get; set; } = null!;
        public List<StudentCourse> StudentCourses { get; set; } = new();
    }
}
