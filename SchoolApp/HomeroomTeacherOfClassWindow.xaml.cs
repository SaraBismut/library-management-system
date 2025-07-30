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
    /// Interaction logic for HomeroomTeacherOfClassWindow.xaml
    /// </summary>
    public partial class HomeroomTeacherOfClassWindow : Window
    {
        public List<HomeroomTeacherOfClass> HomeroomTeachers { get; set; }
        private HomeroomTeacherOfClassBL homeroomTeacherBL = new HomeroomTeacherOfClassBL();


        public HomeroomTeacherOfClassWindow()
        {
            InitializeComponent();
            LoadData();
            DataContext = this;
        }

        private void LoadData()
        {
            try
            {
                HomeroomTeachers = homeroomTeacherBL.GetAll();
                if (HomeroomTeachers == null || HomeroomTeachers.Count == 0)
                    MessageBox.Show("No homeroom teacher data loaded.");
                else
                    Debug.WriteLine($"{HomeroomTeachers.Count} homeroom teachers loaded.");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error loading homeroom teachers: {ex.Message}");
            }
        }
    }
}
