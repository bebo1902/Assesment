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
using WpfApp1.data;
using WpfApp1.model;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for EmployeeWindow.xaml
    /// </summary>
    public partial class EmployeeWindow : Window
    {
        private Employee currentuser;
        public EmployeeWindow(Employee user)
        {
            currentuser = user;
            InitializeComponent();
            loud();
            loudd();
        }
        private void loud()
        {
            using (var db = new Context())
            {
                var result = db.employee.Where(u => u.UserID == currentuser.UserID).ToList();
                data.ItemsSource = result;

            }
        }
        private void loudd()
        {
            using (var db = new Context())
            {
                var result = (from f in db.employee
                              join v in db.request on f.UserID equals v.UserID
                              where f.UserID == currentuser.UserID
                              select new
                              {
                                  f.Name,
                                  v.Status
                              }).ToList();
                grid.ItemsSource = result;

            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(nn.Text) && !string.IsNullOrWhiteSpace(ss.Text))
            {
                using (var db = new Context())
                {
                    var result1 = db.employee.FirstOrDefault(s => s.Name == nn.Text);
                    var req = new Request()
                    {
                        UserID = currentuser.UserID,
                        Status = ss.Text,
                    };
                    db.request.Add(req);
                    db.SaveChanges();
                    loudd();
                    MessageBox.Show("Done Request ");
                }
            }
        }
    }
}
