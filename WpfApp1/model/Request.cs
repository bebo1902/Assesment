using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1.model
{
   public class Request
    {
        [Key]
        public int RequestID { get; set; }
        public int UserID { get; set; }
        [ForeignKey("UserID")]
        public virtual Employee Employee { get; set; }
        public string Status { get; set; }
    }
}
