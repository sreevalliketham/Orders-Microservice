using Microsoft.EntityFrameworkCore;
using DataAccess_Layer.Entities;

namespace DataAccess_Layer.Context
{
    public partial class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Orders> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Orders>(entity =>
            {
                entity.ToTable("Orders");
                entity.HasKey(o => o.Id);             // ✅ PK = Id
                entity.Property(o => o.OrderID)
                      .IsRequired();                  // ✅ just a normal required column
            });

            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.ToTable("OrderItem");
                entity.HasKey(oi => oi.Id);

                // ✅ relationship uses shadow FK property mapped to DB column OrderID
                entity.HasOne<Orders>()
                      .WithMany(o => o.OrderItems)
                      .HasForeignKey("OrderID");      // column in OrderItem table
            });


        }

    }
}
