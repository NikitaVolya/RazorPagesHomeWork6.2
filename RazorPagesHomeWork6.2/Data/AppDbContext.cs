using Microsoft.EntityFrameworkCore;
using RazorPagesHomeWork6._2.Models;


namespace RazorPagesHomeWork6._2.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<ProductModel> Products { get; set; }
        public DbSet<OrderModel> Orders { get; set; }
        public DbSet<OrderProduct> OrderProducts { get; set; }

        public DbSet<EventModel> Events { get; set; }
        public DbSet<ParticipantModel> Participants { get; set; }

        public DbSet<RestraurantModel> Restaurants { get; set; }
        public DbSet<DishModel> Dishes { get; set; }
        public DbSet<CategoryModel> Categories { get; set; }
        public DbSet<DishCategoryModel> DishCategories { get; set; }


        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<OrderProduct>()
                .HasKey(op => new { op.OrderId, op.ProductId });

            modelBuilder.Entity<OrderProduct>()
                .HasOne(op => op.Order)
                .WithMany(o => o.OrderProducts)
                .HasForeignKey(op => op.OrderId);

            modelBuilder.Entity<OrderProduct>()
                .HasOne(op => op.Product)
                .WithMany(p => p.OrderProducts)
                .HasForeignKey(op => op.ProductId);


            modelBuilder.Entity<EventModel>()
                .HasMany(e => e.Participants)
                .WithMany(p => p.Events)
                .UsingEntity(j => j.ToTable("EventParticipants"));


            modelBuilder.Entity<DishCategoryModel>()
            .HasKey(dc => new { dc.DishId, dc.CategoryId });

            modelBuilder.Entity<DishCategoryModel>()
                .HasOne(dc => dc.Dish)
                .WithMany(d => d.DishCategories)
                .HasForeignKey(dc => dc.DishId);

            modelBuilder.Entity<DishCategoryModel>()
                .HasOne(dc => dc.Category)
                .WithMany(c => c.DishCategories)
                .HasForeignKey(dc => dc.CategoryId);
        }
    }
}
