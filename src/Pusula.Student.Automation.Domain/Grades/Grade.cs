using Pusula.Student.Automation.StudentCourses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace Pusula.Student.Automation.Grades
{
    public sealed class Grade : FullAuditedEntity<Guid>
    {
        public Guid StudentCourseId { get; private set; }
        public StudentCourse StudentCourse { get; private set; } = null!;
        public decimal Score { get; private set; }


        private Grade() { }

        public Grade(Guid id, Guid studentCourseId, decimal score) : base(id)
        {
            SetStudentCourseId(studentCourseId);
            SetScore(score);
        }

        public void SetStudentCourseId(Guid studentCourseId)
        {
            Check.NotNull(studentCourseId, nameof(studentCourseId));
            StudentCourseId = studentCourseId;
        }

        public void SetScore(decimal score)
        {
            Check.Range(score, nameof(score), GradeConsts.MinScoreValue, GradeConsts.MaxScoreValue);
            Score = score;
        }
    }
}
