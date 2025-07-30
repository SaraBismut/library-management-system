using BL;
using Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolApp1
{
    public class StudentsViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private List<Student> allStudents;

        private ObservableCollection<Student> displayStudents;
        public ObservableCollection<Student> DisplayStudents
        {
            get => displayStudents;
            set
            {
                displayStudents = value;
                OnPropertyChanged(nameof(DisplayStudents));
            }
        }

        private List<string> classes;
        public List<string> Classes
        {
            get => classes;
            set
            {
                classes = value;
                OnPropertyChanged(nameof(Classes));
            }
        }

        private string selectedClass;
        public string SelectedClass
        {
            get => selectedClass;
            set
            {
                selectedClass = value;
                FilterStudents();
                OnPropertyChanged(nameof(SelectedClass));
            }
        }

        public StudentsViewModel()
        {
            displayStudents = new ObservableCollection<Student>();
            classes = new List<string>();
            selectedClass = string.Empty;

            var bl = new StudentBL();
            allStudents = bl.GetStudents();

            Classes = allStudents
                .Select(s => s.Class)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            Classes.Insert(0, "All");

            SelectedClass = "All";
        }

        private void FilterStudents()
        {
            var filtered = SelectedClass == "All"
                ? allStudents
                : allStudents.Where(s => s.Class == SelectedClass).ToList();

            DisplayStudents = new ObservableCollection<Student>(filtered);
        }

        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}