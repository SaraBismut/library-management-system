using DAL;
using Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL
{
    public class TeacherOfSubjectInClassBL
    {
        public List<TeacherOfSubjectInClass> GetAll()
        {
            return TeacherOfSubjectInClassDAL.GetAll();
        }
    }
}

