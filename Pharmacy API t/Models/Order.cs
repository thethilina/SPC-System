using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Pharmacy_API_t.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public int PharmacyID { get; set; }
        public int DrugID { get; set; }
        public int Quantity { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public object Drug { get; internal set; }
    }
}