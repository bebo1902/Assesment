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
using WpfApp1.data;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new Context())
            {


                var user = db.employee.FirstOrDefault(u => u.Name == nam.Text && u.Password == pass.Password);
                var userr = db.hremployee.FirstOrDefault(u => u.Name == nam.Text && u.Password == pass.Password);
                if (user != null)
                {
                    var ee = new EmployeeWindow(user);
                    ee.Show();
                    this.Close();
                }
                if (userr != null)
                {
                    var hh = new HREmployee();
                    hh.Show(); this.Close();
                }
                else
                {
                    message.Text = "Not Found User Or Password";
                }


            }
        }
    }
}