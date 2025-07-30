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
using System.Net;


namespace DAL
{

    public static class StudentDAL
    {
        //private static readonly string connectionString = @"Data Source=C:\Users\sara bismut\Desktop\school1.db;";
        private static readonly string connectionString =
        $@"Data Source={System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "school.db")};";

        public static List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
  
                    connection.Open();
                    string query = "SELECT ID, FirstName, LastName, HomePhone, BirthdayYear,Class,Address FROM Students";
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                students.Add(new Student()
                                {
                                    ID = reader.GetInt32(0),
                                    FirstName = reader.IsDBNull(1) ? null : reader.GetString(1),
                                    LastName = reader.IsDBNull(2) ? null : reader.GetString(2),
                                    HomePhone = reader.IsDBNull(3) ? null : reader.GetString(3),
                                    BirthdayYear = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4),
                                    Class = reader.IsDBNull(5) ? null : reader.GetString(5),
                                    Address = reader.IsDBNull(6) ? null : reader.GetString(6)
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

            return students;
        }
    }
}
