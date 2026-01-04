using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Pharmacy_API.Models
{
    public class Drug
    {
        [Key]
        public int DrugID { get; set; }

        [Required]
        public string DrugName { get; set; }

        public string DrugType { get; set; }
    }
}