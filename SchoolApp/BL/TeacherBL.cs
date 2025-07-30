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
    public class TeacherBl
    {
        public List<Teacher> GetTeachers()
        {

            List<Teacher> teachers = TeacherDAL.GetAllTeachers();
            return teachers;
        }
    }
}
