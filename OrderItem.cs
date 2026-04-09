using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce_project0._1.Models
{
    public class OrderItem : Base
    {
        public virtual Order Order { get; set; }
        public virtual Product Product { get; set; }
        public virtual CartDetail Quantity { get; set; }
        //public double PricePerUnit { get; set; } 
    }
}
