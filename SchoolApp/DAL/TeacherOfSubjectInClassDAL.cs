using Entities;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public static class TeacherOfSubjectInClassDAL
    {
        private static readonly string connectionString =
            $@"Data Source={Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "school.db")}";

        public static List<TeacherOfSubjectInClass> GetAll()
        {
            var list = new List<TeacherOfSubjectInClass>();
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT IdTeacher, IdSubject, Class FROM TeacherOfSubjectInClass";
                using (var cmd = new SQLiteCommand(query, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new TeacherOfSubjectInClass
                        {
                            IdTeacher = reader.GetInt32(0),
                            IdSubject = reader.GetInt32(1),
                            Class = reader.IsDBNull(2) ? null : reader.GetString(2)
                        });
                    }
                }
            }
            return list;
        }
    }
}

