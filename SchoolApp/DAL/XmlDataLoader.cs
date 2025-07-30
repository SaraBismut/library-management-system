using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DAL
{
    public static class XmlDataLoader
    {
        //private static readonly string connectionString = @"Data Source=C:\Users\sara bismut\Desktop\school1.db;";
        private static readonly string connectionString =
        $@"Data Source={System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "school.db")};";

        public static void LoadFromXml()
        {
            string xmlFile = "SubjectsData.xml";

            XDocument doc = XDocument.Load(xmlFile);

            HashSet<string> insertedSubjects = new HashSet<string>();


            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                foreach (var teacherElement in doc.Descendants("Teacher"))
                {
                    int teacherId = int.Parse(teacherElement.Attribute("Id").Value);

                    foreach (var classElement in teacherElement.Elements("Class"))
                    {
                        string className = classElement.Attribute("Name").Value;

                        foreach (var subjectElement in classElement.Elements("Subject"))
                        {
                            string subjectName = subjectElement.Attribute("Name").Value.Trim();

                            int subjectId = GetOrInsertSubjectId(connection, subjectName);

                            string insertAssignmentQuery = @"
                                INSERT INTO TeacherOfSubjectInClass (IdTeacher, IdSubject, Class)
                                VALUES (@teacherId, @subjectId, @className)";
                            using (var cmd = new SQLiteCommand(insertAssignmentQuery, connection))
                            {
                                cmd.Parameters.AddWithValue("@teacherId", teacherId);
                                cmd.Parameters.AddWithValue("@subjectId", subjectId);
                                cmd.Parameters.AddWithValue("@className", className);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }

                connection.Close();
            }

            Console.WriteLine("Data loaded successfully from XML.");
        }

        private static int GetOrInsertSubjectId(SQLiteConnection connection, string subjectName)
        {
            subjectName = subjectName.Trim();

            string selectQuery = "SELECT ID FROM Subjects WHERE LOWER(SubjectName) = LOWER(@name)";
            using (var selectCmd = new SQLiteCommand(selectQuery, connection))
            {
                selectCmd.Parameters.AddWithValue("@name", subjectName);
                object result = selectCmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }
            }

            int newId = 1;
            string maxIdQuery = "SELECT MAX(ID) FROM Subjects";
            using (var maxCmd = new SQLiteCommand(maxIdQuery, connection))
            {
                object maxResult = maxCmd.ExecuteScalar();
                if (maxResult != DBNull.Value && maxResult != null)
                {
                    newId = Convert.ToInt32(maxResult) + 1;
                }
            }

            string insertQuery = "INSERT INTO Subjects (ID, SubjectName) VALUES (@id, @name)";
            using (var insertCmd = new SQLiteCommand(insertQuery, connection))
            {
                insertCmd.Parameters.AddWithValue("@id", newId);
                insertCmd.Parameters.AddWithValue("@name", subjectName);
                insertCmd.ExecuteNonQuery();
            }

            return newId;
        }



    }
}   
