using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Entities;

namespace Pusula.Student.Automation.Teachers
{
    public class TeacherDto : FullAuditedEntityDto<Guid>, IHasConcurrencyStamp

    {
        public Guid UserId { get; set; }
        public string Name { get; set; } = default!;
        public string Surname { get; set; } = default!;
        public string? Email { get; set; }
        public string? Gender { get; set; }
        public string? PhoneNumber { get; set; }

        // UI için convenience property
        public string FullName => $"{Name} {Surname}";
        public string ConcurrencyStamp { get; set; } = null!;
    }
}
