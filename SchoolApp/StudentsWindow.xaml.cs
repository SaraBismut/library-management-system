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
using System.IO;

namespace SchoolApp1
{
    /// <summary>
    /// Interaction logic for TeachersWindow.xaml
    /// </summary>
    //public partial class StudentsWindow : Window
    //{
    //    public List<Student> Students { get; set; }
    //    public StudentBL StudentBL { get; set; }
    //
    //    public StudentsWindow()
    //    {
    //        InitializeComponent();
    //        StudentBL = new StudentBL();
    //        try
    //        {
    //            Students = StudentBL.GetStudents();
    //
    //            if (Students == null || Students.Count == 0)
    //            {
    //                MessageBox.Show("No students data loaded.");
    //            }
    //            else
    //            {
    //                Debug.WriteLine($"{Students.Count} students loaded.");
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            MessageBox.Show($"Error loading students: {ex.Message}");
    //        }
    //
    //        DataContext = this;
    //    }
    //}
    public partial class StudentsWindow : Window
    {
        public StudentsViewModel ViewModel { get; set; }

        public StudentsWindow()
        {
            InitializeComponent();
            ViewModel = new StudentsViewModel();
            DataContext = ViewModel;
        }
    }
}

