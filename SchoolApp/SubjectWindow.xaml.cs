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
    /// Interaction logic for SubjectWindow.xaml
    /// </summary>
    public partial class SubjectWindow : Window
    {
        public List<Subject> Subjects { get; set; }
        private SubjectBL subjectBL = new SubjectBL();

        public SubjectWindow()
        {
            InitializeComponent();
            LoadData();
            DataContext = this;

        }
        private void LoadData()
        {
            try
            {
                Subjects = subjectBL.GetSubjects();
                if (Subjects == null || Subjects.Count == 0)
                    MessageBox.Show("No subjects data loaded.");
                else
                    Debug.WriteLine($"{Subjects.Count} subjects loaded.");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error loading subjects: {ex.Message}");
            }
        }

    }
}
