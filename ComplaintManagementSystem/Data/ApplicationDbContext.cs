using ComplaintManagementSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ComplaintManagementSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<ComplaintCategory> ComplaintCategories { get; set; }
        public DbSet<ComplaintComment> ComplaintComments { get; set; }
        public DbSet<ComplaintImage> ComplaintImages { get; set; }
        public DbSet<ComplaintHistory> ComplaintHistories { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Complaint>().HasOne(c => c.User).WithMany(u => u.Complaints).HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Complaint>().HasOne(c => c.AssignedAdmin).WithMany().HasForeignKey(c => c.AssignedAdminId).OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ComplaintComment>().HasOne(c => c.Complaint).WithMany(c => c.Comments).HasForeignKey(c => c.ComplaintId).OnDelete(DeleteBehavior.NoAction);

            builder.Entity<ComplaintComment>().HasOne(c => c.User).WithMany().HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}