using Microsoft.EntityFrameworkCore;
using BloodConnectJordan.Models;

namespace BloodConnectJordan.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Campaign> Campaigns { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<VolunteerRegistration> VolunteerRegistrations { get; set; }

        // Configure relationships and constraints
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Campaign>(entity =>
            {
                entity.HasKey(c => c.CampaignId);
                entity.Property(c => c.CampaignId).ValueGeneratedNever();
                entity.Property(c => c.CampaignName).IsRequired().HasMaxLength(200);
                entity.Property(c => c.Description).IsRequired();
                entity.Property(c => c.Location).IsRequired().HasMaxLength(200);
                entity.Property(c => c.RequiredBloodTypes).IsRequired();
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.UserId);
                entity.Property(u => u.UserId).ValueGeneratedNever();
                entity.Property(u => u.Email).IsRequired().HasMaxLength(200);
                entity.Property(u => u.Name).IsRequired().HasMaxLength(200);
                entity.Property(u => u.PasswordHash).IsRequired();
                entity.Property(u => u.Role).IsRequired().HasMaxLength(50);
                entity.Property(u => u.BloodType).HasMaxLength(10);
                entity.Property(u => u.Phone).HasMaxLength(50);
                entity.Property(u => u.City).HasMaxLength(100);
                entity.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<VolunteerRegistration>(entity =>
            {
                entity.HasKey(vr => vr.RegistrationId);
                entity.Property(vr => vr.RegistrationId).ValueGeneratedNever();
                
                entity.HasOne(vr => vr.User)
                    .WithMany()
                    .HasForeignKey(vr => vr.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(vr => vr.Campaign)
                    .WithMany()
                    .HasForeignKey(vr => vr.CampaignId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}