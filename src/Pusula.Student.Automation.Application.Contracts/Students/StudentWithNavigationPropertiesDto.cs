using Pusula.Student.Automation.Courses;
using Pusula.Student.Automation.Teachers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pusula.Student.Automation.Students
{
    public class StudentWithNavigationPropertiesDto
    {
        public StudentDto Student { get; set; } = default!;
        public List<StudentCourseDetailDto> StudentCourses { get; set; } = new();

        public List<CourseDto> Courses { get; set; } = new();

        // 🔽 EKLE
        public List<SGradeDto> Grades { get; set; } = new();
        public List<SAttendanceDto> Attendances { get; set; } = new();
    }

}
