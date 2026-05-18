using Microsoft.EntityFrameworkCore;
using TestWebApp.Models;

namespace TestWebApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Registration> Registrations { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<GalleryItem> GalleryItems { get; set; }
        public DbSet<FounderProfile> FounderProfiles { get; set; }
        public DbSet<Workshop> Workshops { get; set; }
        public DbSet<WorkshopCategory> WorkshopCategories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Registration>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.RegistrationDate).HasDefaultValueSql("datetime('now')");
            });

            modelBuilder.Entity<ContactMessage>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.SubmittedDate).HasDefaultValueSql("datetime('now')");
                entity.Property(e => e.IsRead).HasDefaultValue(false);
            });
        }
    }
}
