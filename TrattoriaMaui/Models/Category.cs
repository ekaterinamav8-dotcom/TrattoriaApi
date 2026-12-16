using System;
using System.Collections.Generic;
using System.Text;

namespace TrattoriaMaui.Models
{
    public class Category
    {
        public int CategoryID { get; set; }
        public string NameRu { get; set; }
        public string NameEn { get; set; }
        public List<Dish> Dishes { get; set; }
    }
}