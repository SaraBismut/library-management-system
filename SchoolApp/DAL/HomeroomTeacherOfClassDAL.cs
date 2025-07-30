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
    public static class HomeroomTeacherOfClassDAL
    {
        private static readonly string connectionString =
            $@"Data Source={Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "school.db")}";

        public static List<HomeroomTeacherOfClass> GetAll()
        {
            var list = new List<HomeroomTeacherOfClass>();
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT IdTeacher, Class FROM HomeroomTeacherOfClass";
                using (var cmd = new SQLiteCommand(query, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new HomeroomTeacherOfClass
                        {
                            IdTeacher = reader.GetInt32(0),
                            Class = reader.IsDBNull(1) ? null : reader.GetString(1)
                        });
                    }
                }
            }
            return list;
        }
    }
}

