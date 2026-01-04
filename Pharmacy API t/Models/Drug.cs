using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Pharmacy_API_t.Models
{
    public class Drug
    {
        public int DrugID { get; set; }
        public string DrugName { get; set; }
        public string DrugType { get; set; }
    }
}