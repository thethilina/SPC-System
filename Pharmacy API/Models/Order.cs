using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Pharmacy_API.Models
{
    public class Order
    {
        [Key]
        public int OrderID { get; set; }

        public int PharmacyID { get; set; }
        public int DrugID { get; set; }
        public int Quantity { get; set; }

        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
    }
}