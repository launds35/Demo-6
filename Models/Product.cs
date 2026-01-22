using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaybeNewMethod.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Article { get; set; }
        public string ProductName { get; set; }
        public int UnitId { get; set; }
        public double Price { get; set; }
        public int SupplierId { get; set; }
        public int FabricId { get; set; }
        public int CategoryId { get; set; }
        public int Discount { get; set; }
        public int Amount { get; set; }
        public string Description { get; set; }
        public string Photo { get; set; }
        public string Unit { get; set; }
        public string Supplier { get; set; }
        public string Fabric { get; set; }
        public string Category { get; set; }
    }
}
