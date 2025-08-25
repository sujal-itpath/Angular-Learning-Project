using Microsoft.EntityFrameworkCore;
using Task_Management.Constants;
using Task_Management.EntityModel;

namespace Task_Management.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<UserEntity> Users { get; set; }
        public DbSet<TaskEntity> Tasks { get; set; }
        public DbSet<StatusEntity> Statuses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // UserEntity configuration
            modelBuilder.Entity<UserEntity>(entity =>
            {
                entity.HasKey(u => u.Id);

                // ✅ Username unique index
                entity.HasIndex(u => u.Email).IsUnique();

                entity.Property(u => u.Email)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(u => u.Password)
                      .IsRequired()
                      .HasMaxLength(255);

                entity.Property(u => u.Name)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(u => u.Role)
                      .HasConversion<string>()   // saves "User" / "Admin"
                      .HasDefaultValue(UserRole.User);

                entity.Property(u => u.IsActive)
                      .HasDefaultValue(true);

                entity.Property(u => u.IsDelete)
                      .HasDefaultValue(false);

                entity.HasMany(u => u.Tasks)
                      .WithOne(t => t.User)
                      .HasForeignKey(t => t.UserId)
                      .OnDelete(DeleteBehavior.Restrict); // Prevent cascade delete
            });

            // StatusEntity configuration
            modelBuilder.Entity<StatusEntity>(entity =>
            {
                entity.HasKey(s => s.Id);

                entity.Property(s => s.Name)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.HasMany(s => s.Tasks)
                      .WithOne(t => t.Status)
                      .HasForeignKey(t => t.StatusId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // TaskEntity configuration
            modelBuilder.Entity<TaskEntity>(entity =>
            {
                entity.HasKey(t => t.Id);

                entity.Property(t => t.TaskName)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(t => t.Description)
                      .HasMaxLength(1000);

                entity.Property(t => t.CreateDate)
                      .HasDefaultValueSql("GETUTCDATE()"); // SQL Server default

                entity.Property(t => t.IsDelete)
                      .HasDefaultValue(false);
            });
        }
    }
}
