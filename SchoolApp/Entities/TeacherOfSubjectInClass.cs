using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class TeacherOfSubjectInClass
    {
        public int IdTeacher { get; set; }
        public int IdSubject { get; set; }
        public string Class { get; set; }
    }
}
