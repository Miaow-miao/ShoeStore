using System.Data.Entity;
namespace ShoeStore.Models
{
    public class StoreContext : DbContext
    {
        public StoreContext() : base("name=ShoeStoreContext") { }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductSize> ProductSizes { get; set; }
        public DbSet<PickupPoint> PickupPoints { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(10, 2);
            modelBuilder.Entity<Product>().Property(p => p.DiscountPercent).HasPrecision(5, 2);
            modelBuilder.Entity<OrderItem>().Property(p => p.UnitPrice).HasPrecision(10, 2);
            base.OnModelCreating(modelBuilder);
        }
    }
}
