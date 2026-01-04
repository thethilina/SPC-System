using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Pharmacy_API.Models
{
    public class CreateOrderDto
    {
        public int PharmacyID { get; set; }
        public int DrugID { get; set; }
        public int Quantity { get; set; }
    }
}