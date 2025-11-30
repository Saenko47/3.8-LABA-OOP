using System;
using System.Collections.Generic;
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

namespace laba8
{
    /// <summary>
    /// Логика взаимодействия для AddStudent.xaml
    /// </summary>
    public partial class AddStudent : Window
    {
        const string FIRST_NAME_PLACEHOLDER = "First Name";
        const string LAST_NAME_PLACEHOLDER = "Last Name";
        const string AGE_PLACEHOLDER = "Age";

        public static event  Action<Student> AddStudentEvent;

        public AddStudent()
        {
            InitializeComponent();
        }

        private void SomethigIsFocused(object sender, RoutedEventArgs e) 
        { 
            var student = (TextBox)sender;
         switch (student.Text)
            {
              case FIRST_NAME_PLACEHOLDER:
                    student.Text = "";
                    break;
                case LAST_NAME_PLACEHOLDER:
                    student.Text = "";
                    break;
                case AGE_PLACEHOLDER:
                    student.Text = "";
                    break;

            }
        }
        private void SomethigIsUnfocused(object sender, RoutedEventArgs e)
        {
            var student = (TextBox)sender;
            switch (student.Name)
            {
                case "FName":
                    if (string.IsNullOrEmpty(FName.Text)) FName.Text = FIRST_NAME_PLACEHOLDER;
                    break;
                case "LName":
                    if (string.IsNullOrEmpty(LName.Text)) LName.Text = LAST_NAME_PLACEHOLDER;
                    break;
                case "Age":
                    if (string.IsNullOrEmpty(Age.Text)) Age.Text = AGE_PLACEHOLDER;
                    break;

            }
        }
        private void AddNewStudent() 
        {
            var st = Deser.DeserializeCandidates();
            List<Student> students = [.. st];
            Gender gen = (Gender)Enum.Parse(typeof(Gender), StuGender.Text);
            Student newSt = new Student(FName.Text, LName.Text, int.Parse(Age.Text), gen);
            students.Add(newSt);
            MessageBox.Show($"{FName.Text} {LName.Text} was added!!!");

            AddStudentEvent.Invoke(newSt);



        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(FName.Text) || FName.Text == FIRST_NAME_PLACEHOLDER) 
            {
                MessageBox.Show("Wrong Fist Name Format");
                return;
            }
            if (string.IsNullOrEmpty(LName.Text) || LName.Text == LAST_NAME_PLACEHOLDER)
            {
                MessageBox.Show("Wrong Last Name Format");
                return;
            }
            if (!int.TryParse(Age.Text, out int age) || age < 6 || age > 18)
            {
                MessageBox.Show("Wrong Age Format");
                return;
            }
            if (StuGender.SelectedItem == null)
            {
                MessageBox.Show("Wrong Gender Format");
                return;
            }
            AddNewStudent();

        }
    }
}
