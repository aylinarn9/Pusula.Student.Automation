using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pusula.Student.Automation.Teachers
{
    public class SCommentDto
    {

  
            public Guid Id { get; set; }
            public Guid StudentCourseId { get; set; }
            public string Content { get; set; } = default!;
            public DateTime CreationTime { get; set; }
        
    }
}
