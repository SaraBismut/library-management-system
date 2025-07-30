using DAL;
using Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class StudentBL
    {
        public List<Student> GetStudents()
        {

            List<Student> students = StudentDAL.GetAllStudents();
            return students;
        }
    }
}
