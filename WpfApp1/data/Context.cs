using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp1.model;

namespace WpfApp1.data
{
   public class Context:DbContext
    {
        public DbSet<Employee> employee { get; set; }
        public DbSet<Hremployee> hremployee { get; set; }
        public DbSet<Request> request { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=COM170-LAB3\\SQLEXPRESS;Initial Catalog=Basic_HR_System;Integrated Security=True;Trust Server Certificate=True");
        }
    }
}
