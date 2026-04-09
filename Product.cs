using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce_project0._1.Models
{
    public class Product : Base
    {
        public string ProductName { get; set; }
        public string ProDescription { get; set; }
        public double Price { get; set; }
        public int StockQuantity { get; set; }
        public bool IsAvailable => StockQuantity > 0;
        public virtual Category Category { get; set; }
    }
}
