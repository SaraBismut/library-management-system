using Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.IO;


namespace DAL
{

    public class TeacherResult
    {
        public List<Teacher> Teachers { get; set; }
        public string StatusMessage { get; set; }
    }

    public static class TeacherDAL
    {
        //private static readonly string connectionString = @"Data Source=C:\Users\sara bismut\Desktop\school1.db;";
        private static readonly string connectionString =
        $@"Data Source={System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "school.db")};";


        public static List<Teacher> GetAllTeachers()
        {
            List<Teacher> teachers = new List<Teacher>();
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT ID, FirstName, LastName, Phone, MailAddress FROM Teachers";
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                teachers.Add(new Teacher()
                                {
                                    ID = reader.GetInt32(0),
                                    FirstName = reader.IsDBNull(1) ? null : reader.GetString(1),
                                    LastName = reader.IsDBNull(2) ? null : reader.GetString(2),
                                    Phone = reader.IsDBNull(3) ? null : reader.GetString(3),
                                    MailAddress = reader.IsDBNull(4) ? null : reader.GetString(4)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            return teachers;
        }
    }
}
