using Pusula.Student.Automation.StudentCourses;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace Pusula.Student.Automation.Comments
{
    public sealed class Comment : FullAuditedEntity<Guid>
    {
        public Guid StudentCourseId { get; private set; }
        public StudentCourse StudentCourse { get; private set; } = null!;
        [NotNull] public string Content { get; private set; }

        private Comment()
        {
            Content = string.Empty;
        }

        public Comment(Guid id, Guid studentCourseId, string content) : base(id)
        {
            SetStudentCourseId(studentCourseId);
            SetContent(content);
        }

        public void SetStudentCourseId(Guid studentCourseId)
        {
            Check.NotNull(studentCourseId, nameof(studentCourseId));
            StudentCourseId = studentCourseId;
        }

        public void SetContent(string content)
        {
            Check.NotNull(content, nameof(content));
            Check.Length(content, nameof(content), CommentConsts.MaxContentLength, CommentConsts.MinContentLength);
            Content = content;
        }
    }
}
