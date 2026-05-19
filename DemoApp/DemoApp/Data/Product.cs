using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoApp.Helpers
{
    public class Product
    {
        public int Id { get; set; }
        public string Article {  get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }

        public decimal Price { get; set; } //150.00m - m на конце обязательно
        public string Manufacturer { get; set; }
        public string Supplier { get; set; }
        public string Category { get; set; }
        public decimal Discount { get; set; } //изменён тип данных
        public int Stock { get; set; }
        public string Description { get; set; }
        public string Photo { get; set; }
    }
}
