using Pusula.Student.Automation.Attendances;
using Pusula.Student.Automation.Comments;
using Pusula.Student.Automation.Courses;
using Pusula.Student.Automation.Grades;
using Pusula.Student.Automation.Students;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace Pusula.Student.Automation.StudentCourses
{
    public sealed class StudentCourse : FullAuditedEntity<Guid>
    {
        public Guid StudentId { get; private set; }
        public Guid CourseId { get; private set; }

        public Ogrenci Student { get; private set; } = null!;
        public Course Course { get; private set; } = null!;

        public ICollection<Grade> Grades { get; private set; } = new List<Grade>();
        public ICollection<Comment> Comments { get; private set; } = new List<Comment>();
        public ICollection<Attendance> Attendances { get; private set; } = new List<Attendance>();

        private StudentCourse() { } 

        public StudentCourse(Guid id, Guid studentId, Guid courseId) : base(id)
        {
            SetStudentId(studentId);
            SetCourseId(courseId);
        }

        public void SetStudentId(Guid studentId)
        {
            Check.NotNull(studentId, nameof(studentId));
            StudentId = studentId;
        }

        public void SetCourseId(Guid courseId)
        {
            Check.NotNull(courseId, nameof(courseId));
            CourseId = courseId;
        }
    }
}
