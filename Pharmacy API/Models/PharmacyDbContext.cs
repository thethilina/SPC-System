using System.Data.Entity;

namespace Pharmacy_API.Models
{
    public class PharmacyDbContext : DbContext
    {
        public PharmacyDbContext() : base("name=SPC-System") { }

        public DbSet<Drug> Drugs { get; set; }
        public DbSet<Pharmacy> Pharmacies { get; set; }
        public DbSet<Order> Orders { get; set; }
    }
}
