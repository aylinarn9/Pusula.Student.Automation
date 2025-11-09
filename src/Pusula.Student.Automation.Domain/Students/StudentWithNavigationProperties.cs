using Pusula.Student.Automation.StudentCourses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pusula.Student.Automation.Students
{
    public class StudentWithNavigationProperties
    {
        public Ogrenci Student { get; set; } = null!;
        public List<StudentCourse> StudentCourses { get; set; } = new();
    }
}
