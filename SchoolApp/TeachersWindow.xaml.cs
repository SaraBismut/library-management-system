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
    public partial class TeachersWindow : Window
    {
        public List<Teacher> Teachers { get; set; }
        public TeacherBl TeacherBl { get; set; }

        public TeachersWindow()
        {
            InitializeComponent();
            TeacherBl = new TeacherBl();

            try
            {
                Teachers = TeacherBl.GetTeachers();

                if (Teachers == null || Teachers.Count == 0)
                {
                    MessageBox.Show("No teachers data loaded.");
                }
                else
                {
                    Debug.WriteLine($"{Teachers.Count} teachers loaded.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading teachers: {ex.Message}");
            }

            DataContext = this;
        }
    }
}
