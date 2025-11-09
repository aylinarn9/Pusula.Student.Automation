using Pusula.Student.Automation.StudentCourses;
using Pusula.Student.Automation.Teachers;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace Pusula.Student.Automation.Courses
{
    public sealed class Course : FullAuditedAggregateRoot<Guid>
    {
        [NotNull] public string Name { get; private set; }

       
        public Guid TeacherId { get; private set; }

        public string? CourseCode { get; private set; }
        public int Credit { get; private set; }
        public CourseStatus Status { get; private set; } = CourseStatus.NotStarted;

        // Navigation
        public Teacher Teacher { get; private set; } = null!;
        public ICollection<StudentCourse> StudentCourses { get; private set; } = new List<StudentCourse>();


        private Course()
        {
            Name = string.Empty;
            Status = CourseStatus.NotStarted;
        }

        public Course(Guid id, string name, int credit, Guid teacherId, string? courseCode = null) : base(id)
        {
            SetName(name);
            SetCredit(credit);
            SetTeacherId(teacherId);
            SetCourseCode(courseCode);
            Status = CourseStatus.NotStarted;
        }

        public void SetName(string name)
        {
            Check.NotNull(name, nameof(name));
            Check.Length(name, nameof(name), CourseConsts.MaxNameLength, CourseConsts.MinNameLength);
            Name = name;
        }

        public void SetCredit(int credit)
        {
            Check.Range(credit, nameof(credit), CourseConsts.MinCreditValue, CourseConsts.MaxCreditValue);
            Credit = credit;
        }

        public void SetTeacherId(Guid teacherId)
        {
            Check.NotNull(teacherId, nameof(teacherId));
            TeacherId = teacherId;
        }

        public void SetCourseCode(string? code)
        {
        
            Check.Length(code, nameof(code), CourseConsts.MaxCourseCodeLength);
            CourseCode = code;
        }

        public void UpdateStatus(CourseStatus newStatus)
        {
            Status = newStatus;
        }
    }


}
