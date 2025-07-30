using BL;
using Entities;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SchoolApp1
{
    /// <summary>
    /// Interaction logic for TeacherOfSubjectInClassWindow.xaml
    /// </summary>
    public partial class TeacherOfSubjectInClassWindow : Window
    {
        public List<TeacherOfSubjectInClass> TeacherOfSubjectInClasses { get; set; }
        private TeacherOfSubjectInClassBL teacherOfSubjectInClassBL = new TeacherOfSubjectInClassBL();

        public TeacherOfSubjectInClassWindow()
        {
            InitializeComponent();
            LoadData();
            DataContext = this;
        }

        private void LoadData()
        {
            try
            {
                TeacherOfSubjectInClasses = teacherOfSubjectInClassBL.GetAll();
                if (TeacherOfSubjectInClasses == null || TeacherOfSubjectInClasses.Count == 0)
                    MessageBox.Show("No teacher-subject-class data loaded.");
                else
                    Debug.WriteLine($"{TeacherOfSubjectInClasses.Count} records loaded.");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error loading teacher-subject-class data: {ex.Message}");
            }
        }

    }
}

