using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Suppliers_API.Models
{
    public class Order
    {
        [Key]
        public int OrderID { get; set; }

        [Required]
        public int PharmacyID { get; set; }

        [Required]
        public int DrugID { get; set; }  
        [Required]
        public int Quantity { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Pending"; 
        [ForeignKey("DrugID")]
        public virtual Drug Drug { get; set; }
    }
}
