using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace Pusula.Student.Automation.Courses
{
    public class CourseDto : FullAuditedEntityDto<Guid>, IHasConcurrencyStamp
    {
        public string Name { get; set; } = default!;
        public string? CourseCode { get; set; }
        public int Credit { get; set; }
        public Guid TeacherId { get; set; }
        public string? TeacherName { get; set; }
        public CourseStatus Status { get; set; }
        public string ConcurrencyStamp { get; set; } = null!;
    }
}
