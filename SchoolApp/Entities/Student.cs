using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Student
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string HomePhone { get; set; }
        public int? BirthdayYear { get; set; } // שים לב ל-int? בשביל null
        public string Class { get; set; }
        public string Address { get; set; }
    }
}
