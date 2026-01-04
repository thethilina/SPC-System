using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.Data.Entity;

namespace SupplierTender_API.Models
{
    public class SPCContext : DbContext
    {
        public SPCContext() : base("name=SPC-System") { }

        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Tender> Tenders { get; set; }
        public DbSet<TenderProposal> TenderProposals { get; set; }
        public DbSet<Drug> Drugs { get; set; }
        public DbSet<Order> Orders { get; set; }
    }
}
