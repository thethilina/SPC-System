using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace SupplierTender_API.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public int PharmacyID { get; set; }
        public int DrugID { get; set; }
        public int Quantity { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }

       
        public virtual Drug Drug { get; set; }
    }
}
