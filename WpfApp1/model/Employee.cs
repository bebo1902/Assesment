using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.model
{
   public class Employee
    {

        [Key]
        public int UserID { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }

        public string Role { get; set; }
        public string job_title { get; set; }
        public decimal salary { get; set; }
    }
}
