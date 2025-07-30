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
    public static class SubjectDAL
    {
        private static readonly string connectionString =
            $@"Data Source={Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "school.db")}";

        public static List<Subject> GetAllSubjects()
        {
            var list = new List<Subject>();
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT ID, SubjectName FROM Subjects";
                using (var cmd = new SQLiteCommand(query, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Subject
                        {
                            ID = reader.GetInt32(0),
                            SubjectName = reader.IsDBNull(1) ? null : reader.GetString(1)
                        });
                    }
                }
            }
            return list;
        }
    }
}

