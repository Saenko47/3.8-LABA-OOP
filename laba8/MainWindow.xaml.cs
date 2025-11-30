using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace laba8
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = new MVVMmodel(Deser.DeserializeCandidates());
            this.Closing += (s, e) =>
            {
                Ser.SerializeCandidates(((MVVMmodel)DataContext).Students.ToArray());
            };
        }
        public void Add_Student(object sender, EventArgs eventArgs) 
        { 
         AddStudent addStudentWindow = new AddStudent();
            addStudentWindow.Show();
        }


    }
}