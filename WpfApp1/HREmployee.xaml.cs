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
    /// Interaction logic for HREmployee.xaml
    /// </summary>
    public partial class HREmployee : Window
    {
        public HREmployee()
        {
            InitializeComponent();
            loud();
            loudd();
        }

        private void loud()
        {
            using (var db = new Context())
            {
                var result = db.employee.ToList();
                data.ItemsSource = result;
            }

        }
        private void loudd()
        {
            using (var db = new Context())
            {
                var result = (from f in db.employee
                              join v in db.request on f.UserID equals v.UserID
                              where v.Status == "Pending"
                              select new
                              {
                                  f.Name,
                                  v.Status,
                                  v.RequestID
                              }).ToList();
                grid.ItemsSource = result;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            dynamic select = grid.SelectedItem;
            if (grid.SelectedItem != null)
            {
                int id = select.RequestID;
                using (var db = new Context())
                {
                    var result = db.request.FirstOrDefault(f => f.RequestID == id);
                    if (result != null)
                    {
                        result.Status = (comb.SelectedItem as ComboBoxItem).Content.ToString();
                    }
                    db.SaveChanges();
                    loudd();
                    MessageBox.Show("Update Successfully");
                }
            }
        }



        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(nam.Text) && !string.IsNullOrWhiteSpace(pass.Text) && !string.IsNullOrWhiteSpace(rol.Text) && !string.IsNullOrWhiteSpace(job.Text) && !string.IsNullOrWhiteSpace(sala.Text))
            {
                if (int.TryParse(pass.Text, out int p) && decimal.TryParse(sala.Text, out decimal s))
                {
                    using (var db = new Context())
                    {
                        var add = new Employee()
                        {
                            Name = nam.Text,
                            Password = pass.Text,
                            job_title = job.Text,
                            Role = rol.Text,
                            salary = decimal.Parse(sala.Text),

                        };
                        db.employee.Add(add);
                        db.SaveChanges();
                        loud();
                        MessageBox.Show("Addad Successfully");
                    }
                }
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            dynamic select = data.SelectedItem;
            if (data.SelectedItem != null)
            {
                int id = select.UserID;
                using (var db = new Context())
                {
                    var result = db.employee.FirstOrDefault(w => w.UserID == id);
                    if (result != null)
                    {
                        result.salary = decimal.Parse(sala.Text);
                        result.job_title = job.Text;
                        result.Role = rol.Text;
                        result.Name = nam.Text;
                        result.Password = pass.Text;

                    }
                    db.SaveChanges();
                    loud();
                    MessageBox.Show("Update Successfully");
                }
            }
        }

        private void data_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            dynamic tt = data.SelectedItem;
            if (data.SelectedItem != null)
            {
                var row = tt;
                nam.Text = row.Name;
                pass.Text = row.Password;
                rol.Text = row.Role;
                sala.Text = row.salary.ToString();
                job.Text = row.job_title;
            }
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            dynamic select = data.SelectedItem;
            if (data.SelectedItem != null)
            {
                int id = select.UserID;
                using (var db = new Context())
                {
                    var result = db.employee.FirstOrDefault(w => w.UserID == id);
                    var resultt = db.request.FirstOrDefault(w => w.UserID == id);


                    if (result != null&&resultt !=null)
                    {
                        db.request.Remove(resultt);
                        db.employee.Remove(result);
                        db.SaveChanges();
                        loud();
                        MessageBox.Show("Update Successfully");
                    }

                }
            }
        }
    }
}
