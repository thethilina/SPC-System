using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Suppliers_API.Models
{
    public class Drug
    {
        [Key]
        public int DrugID { get; set; }

        [Required]
        public string DrugName { get; set; }

        public string DrugType { get; set; }

        [JsonIgnore]
        public virtual ICollection<WarehouseStock> WarehouseStock { get; set; }
        
    }
}
