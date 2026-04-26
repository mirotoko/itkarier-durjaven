using EquipmentRental.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRental.Data.Persistence
{
    public class ApplicationDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }

        public DbSet<Equipment> Equipment { get; set; }
        public DbSet<Request> Requests { get; set; }
        public DbSet<RequestEquipment> RequestEquipment { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Equipment>()
                .HasKey(e => e.Id);

            builder.Entity<Request>()
                .HasKey(e => e.Id);

            builder.Entity<RequestEquipment>(e =>
            {
                e.HasKey(re => new { re.RequestId, re.EquipmentId });
                e.HasOne(re => re.Equipment)
                    .WithMany(eq => eq.RequestEquipment);
            });
        }
    }
}