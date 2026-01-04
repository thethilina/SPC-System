using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SupplierTender_API.Models
{
    public class Supplier
    {
        [Key]
        public int SupplierID { get; set; }

        [Required]
        public string SupplierName { get; set; }

        [Required]
        public string LicenseNumber { get; set; }

        public string ContactInfo { get; set; }

        public string Password { get; set; }

        public DateTime RegisteredAt { get; set; }

        public virtual ICollection<TenderProposal> TenderProposals { get; set; }
    }
}
