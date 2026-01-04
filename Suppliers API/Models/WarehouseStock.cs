using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;  
using System.Linq;
using System.Web;

namespace Suppliers_API.Models
{
    public class WarehouseStock
    {
        [Key]  
        public int StockID { get; set; }

        public int DrugID { get; set; }
        public int Quantity { get; set; }
        public DateTime LastUpdated { get; set; }

        [JsonIgnore]
        public virtual Drug Drug { get; set; }
    }
}