using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace laba8
{
    public enum Gender 
    { 
    Male,
    Female,
    NonBinary,
    Helicopter
    }
    public class Student: INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string firstName;
        public string surname;
        public int age;
        public Gender sGender;

        public Student() { }

        public Student(string firstName, string surname, int age, Gender gender)
        {
            this.firstName = firstName;
            this.surname = surname;
            this.age = age;
            this.sGender = gender;
            Id = Deser.GetNextId();
        }
        public string FirstName
        {
            get { return firstName; }
            set 
            { 
              
                firstName = value;
                OnPropertyChanged("FirstName");
            }
        }
        public string Surname
        {
            get { return surname; }
            set 
            { 
                surname = value;
                OnPropertyChanged("Surname");
            }
        }
        public int Age
        {
            get { return age; }
            set 
            { 
                age = value;
                OnPropertyChanged("Age");
            }
        }
        public Gender Gender 
        {
            get { return sGender; }
            set 
            {
                sGender = value;
                OnPropertyChanged("Gender");
            }
        }

        public IEnumerable<Gender> gendersValues => Enum.GetValues(typeof(Gender)).Cast<Gender>();

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    }
}
