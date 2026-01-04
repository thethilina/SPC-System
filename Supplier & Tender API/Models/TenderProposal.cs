using System;
using System.ComponentModel.DataAnnotations;

namespace SupplierTender_API.Models
{
    public class TenderProposal
    {
        [Key]
        public int ProposalID { get; set; }

        public int TenderID { get; set; }
        public int SupplierID { get; set; }

        public decimal OfferedPrice { get; set; }
        public int Quantity { get; set; }
        public DateTime ProposalDate { get; set; }
        public string Status { get; set; }

        public virtual Tender Tender { get; set; }
        public virtual Supplier Supplier { get; set; }
    }
}
