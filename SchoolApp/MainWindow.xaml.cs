using BL;
using DAL;
using SchoolApp1;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SchoolApp1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            StudentsWindow studentsWindow = new StudentsWindow();
            studentsWindow.Show();
        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            TeachersWindow teacherWindow = new TeachersWindow();
            teacherWindow.Show();
        }

        private void LoadXmlButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                XmlDataLoader.LoadFromXml();
                MessageBox.Show("Data was successfully loaded from the XML file.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error while loading data from XML: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_HomeroomTeacher_Click(object sender, RoutedEventArgs e)
        {
            var window = new HomeroomTeacherOfClassWindow();
            window.Show();
        }

        private void Button_Subjects_Click(object sender, RoutedEventArgs e)
        {
            var window = new SubjectWindow();
            window.Show();
        }

        private void Button_TeacherOfSubjectInClass_Click(object sender, RoutedEventArgs e)
        {
            var window = new TeacherOfSubjectInClassWindow();
            window.Show();
        }


    }
}
