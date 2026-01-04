using System.Data.Entity;

namespace Suppliers_API.Models
{
    public class SPCDbContext : DbContext
    {
        public SPCDbContext() : base("name=SPC-System") { }

        public DbSet<Drug> Drugs { get; set; }
        public DbSet<WarehouseStock> WarehouseStock { get; set; }
        public DbSet<Order> Orders { get; set; }
   
    }
}
