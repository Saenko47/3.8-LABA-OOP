using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace laba8
{
    internal class MVVMmodel: INotifyPropertyChanged
    {
        public ObservableCollection<Student> Students { get; set; }
        public ICommand DeleteCandidateCommand { get; }

        private Student _selectedCandidate;

        public Student SelectedCandidate
        {
            get => _selectedCandidate;
            set { _selectedCandidate = value; OnPropertyChanged(nameof(SelectedCandidate)); }
        }
        private void DeleteCandidate(object parameter)
        {

            if (parameter is Student student)
            {
                Students.Remove(student);

                Student[] students = Deser.DeserializeCandidates();
                students = students.Where(c => c.Id != student.Id).ToArray();
                Ser.SerializeCandidates(students);
            }

        }

        private bool CanDeleteCandidate(object parameter)
        {
            return parameter is Student; // кнопка будет включена только при выборе кандидата
        }


        public MVVMmodel(Student[] students)
        {
            Students = new ObservableCollection<Student>(students);
            DeleteCandidateCommand = new RelayCommand(DeleteCandidate, CanDeleteCandidate);
            AddStudent.AddStudentEvent += AddNewStudent;


        }

       private void AddNewStudent(object parameter)
        {
            if (parameter is Student) 
            { 
            Students.Add((Student)parameter);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
