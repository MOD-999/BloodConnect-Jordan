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

            modelBuilder.Entity<VolunteerRegistration>()
                .HasKey(vr => vr.RegistrationId);

            modelBuilder.Entity<VolunteerRegistration>()
                .HasOne(vr => vr.User)
                .WithMany()
                .HasForeignKey(vr => vr.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<VolunteerRegistration>()
                .HasOne(vr => vr.Campaign)
                .WithMany()
                .HasForeignKey(vr => vr.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}