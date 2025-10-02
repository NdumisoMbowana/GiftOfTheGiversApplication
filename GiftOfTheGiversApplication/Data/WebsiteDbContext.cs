using Microsoft.EntityFrameworkCore;

namespace GiftOfTheGiversApplication.Data
{
    public class WebsiteDbContext:DbContext
    {
        public WebsiteDbContext(DbContextOptions<WebsiteDbContext> options) : base(options)
        {
        }
        // Define DbSets for your entities
        public DbSet<Models.User> Users { get; set; }
        public DbSet<Models.Project> Projects { get; set; }
        public DbSet<Models.VolunteerRegistration> VolunteerRegistrations { get; set; }
        public DbSet<Models.Donation> Donations { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure relationships and constraints if needed
            modelBuilder.Entity<Models.VolunteerRegistration>()
                .HasOne(vr => vr.User)
                .WithMany(u => u.VolunteerRegistrations)
                .HasForeignKey(vr => vr.UserId);
            modelBuilder.Entity<Models.VolunteerRegistration>()
                .HasOne(vr => vr.Project)
                .WithMany(p => p.VolunteerRegistrations)
                .HasForeignKey(vr => vr.ProjectId);
            modelBuilder.Entity<Models.Donation>()
                .HasOne(d => d.User)
                .WithMany(u => u.Donations)
                .HasForeignKey(d => d.UserId);
            modelBuilder.Entity<Models.Donation>()
                .HasOne(d => d.Project)
                .WithMany(p => p.Donations)
                .HasForeignKey(d => d.ProjectId);
        }
    }
}
