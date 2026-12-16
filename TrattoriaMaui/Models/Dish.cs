using System;
using System.Collections.Generic;
using System.Text;

namespace TrattoriaMaui.Models
{
    public class Dish
    {
        public int DishID { get; set; }
        public string NameRu { get; set; }
        public int? WeightGrams { get; set; }
        public decimal Price { get; set; }
    }
}
