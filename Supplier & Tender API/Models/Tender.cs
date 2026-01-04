using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SupplierTender_API.Models
{
    public class Tender
    {
        [Key]
        public int TenderID { get; set; }

        public int DrugID { get; set; }

        public int RequestedQuantity { get; set; }

        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual Drug Drug { get; set; }
        public virtual ICollection<TenderProposal> TenderProposals { get; set; }
    }
}
