using Microsoft.EntityFrameworkCore;
using ProjectGasStation.Entities;

namespace ProjectGasStation.Data
{
    public class DataContext : DbContext
    {
        public DataContext() { }

        public DataContext(DbContextOptions<DataContext> options) : base(options) { }

        public DbSet<Fuel> Fuels => Set<Fuel>();
        public DbSet<Seller> Sellers => Set<Seller>();
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<FuelSale> FuelSales => Set<FuelSale>();
        public DbSet<FuelSupply> FuelSupplies => Set<FuelSupply>();
        public DbSet<FuelSupplyItem> FuelSupplyItems => Set<FuelSupplyItem>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                
                optionsBuilder.UseNpgsql("Host=127.0.0.1;Port=5432;Database=GasStationDb;Username=postgres;Password=ulstuEZ26");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Один-ко-многим: FuelSupply -> Supplier
            modelBuilder.Entity<FuelSupply>()
                .HasOne(fs => fs.Supplier)
                .WithMany(s => s.FuelSupplies)
                .HasForeignKey(fs => fs.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            // Один-ко-многим: FuelSale -> Fuel
            modelBuilder.Entity<FuelSale>()
                .HasOne(fs => fs.Fuel)
                .WithMany(f => f.FuelSales)
                .HasForeignKey(fs => fs.FuelId)
                .OnDelete(DeleteBehavior.Restrict);

            // Один-ко-многим: FuelSale -> Seller
            modelBuilder.Entity<FuelSale>()
                .HasOne(fs => fs.Seller)
                .WithMany(s => s.FuelSales)
                .HasForeignKey(fs => fs.SellerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Многие-ко-многим через промежуточную таблицу FuelSupplyItem
            modelBuilder.Entity<FuelSupplyItem>()
                .HasOne(i => i.FuelSupply)
                .WithMany(fs => fs.FuelSupplyItems)
                .HasForeignKey(i => i.FuelSupplyId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FuelSupplyItem>()
                .HasOne(i => i.Fuel)
                .WithMany(f => f.FuelSupplyItems)
                .HasForeignKey(i => i.FuelId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}