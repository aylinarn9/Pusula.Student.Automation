using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pusula.Student.Automation.Students
{
    public class AttendanceDto
    {
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; } // True → katıldı, False → devamsız
    }
}
