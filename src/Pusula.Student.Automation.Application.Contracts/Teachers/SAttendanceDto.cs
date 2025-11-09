using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pusula.Student.Automation.Teachers
{
    public class SAttendanceDto
    {
        public Guid Id { get; set; }
        public Guid StudentCourseId { get; set; }
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }
        public DateTime CreationTime { get; set; }
    }
}
