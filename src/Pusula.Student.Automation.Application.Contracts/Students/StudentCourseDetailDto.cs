using Pusula.Student.Automation.Courses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace Pusula.Student.Automation.Students
{
    public class StudentCourseDetailDto : FullAuditedEntityDto<Guid>, IHasConcurrencyStamp
    {
               
        public Guid StudentId { get; set; }
        public Guid CourseId { get; set; }
        public string CourseName { get; set; } = default!;
        public string? CourseCode { get; set; }
        public int Credit { get; set; }
        public CourseStatus Status { get; set; }
        public string ConcurrencyStamp { get; set; } = null!;

        // Alt ilişkiler
        public List<GradeDto> Grades { get; set; } = new();
        public List<CommentDto> Comments { get; set; } = new();
        public List<AttendanceDto> Attendances { get; set; } = new();
    }
}
