using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace Pharmacy_API_t.Models
{
    public class SPCContext : DbContext
    {
        public SPCContext() : base("SPC-System") { }

        public DbSet<Drug> Drugs { get; set; }
        public DbSet<Order> Orders { get; set; }

    }
}