using Pusula.Student.Automation.StudentCourses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace Pusula.Student.Automation.Attendances
{
    public sealed class Attendance : FullAuditedEntity<Guid>
    {
        public Guid StudentCourseId { get; private set; }
        public StudentCourse StudentCourse { get; private set; } = null!;
        public DateTime Date { get; private set; }
        public bool IsPresent { get; private set; }

        private Attendance() { }

        public Attendance(Guid id, Guid studentCourseId, DateTime date, bool isPresent) : base(id)
        {
            SetStudentCourseId(studentCourseId);
            SetDate(date);
            SetPresence(isPresent);
        }

        public void SetStudentCourseId(Guid studentCourseId)
        {
            Check.NotNull(studentCourseId, nameof(studentCourseId));
            StudentCourseId = studentCourseId;
        }

        public void SetDate(DateTime date)
        {
            Check.NotNull(date, nameof(date));
            Date = date;
        }

        public void SetPresence(bool isPresent)
        {
            IsPresent = isPresent;
        }
    }
}
