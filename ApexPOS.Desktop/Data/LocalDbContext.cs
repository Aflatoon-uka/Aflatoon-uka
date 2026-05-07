using Microsoft.EntityFrameworkCore;
using ApexPOS.Shared.Models;

namespace ApexPOS.Desktop.Data
{
    public class LocalDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleItem> SaleItems { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<SyncLog> SyncLogs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=local_apexpos.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SaleItem>()
                .HasOne<Sale>()
                .WithMany(s => s.Items)
                .HasForeignKey(si => si.SaleId);
        }
    }
}
