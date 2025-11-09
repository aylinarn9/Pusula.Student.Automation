using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pusula.Student.Automation.Teachers
{
    public class SStudentCourseDto
    {

        public Guid Id { get; set; }
        public Guid StudentId { get; set; }
        public Guid CourseId { get; set; }

        // Opsiyonel gösterim alanları (UI için)
        public string? StudentName { get; set; }
        public string? CourseName { get; set; }
    }
}
