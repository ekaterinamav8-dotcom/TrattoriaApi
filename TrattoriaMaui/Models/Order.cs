using System;
using System.Collections.Generic;
using System.Text;

namespace TrattoriaMaui.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public int GuestID { get; set; }
        public int TableID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
    }
}