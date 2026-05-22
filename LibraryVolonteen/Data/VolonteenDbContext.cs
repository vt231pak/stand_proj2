using Volonteen.Models;
using Microsoft.EntityFrameworkCore;

namespace Volonteen
{
    public class VolonteenDbContext : DbContext
    {
        public VolonteenDbContext(DbContextOptions<VolonteenDbContext> options)
            : base(options) { }

        public DbSet<Event> Events { get; set; } = null!;
        public DbSet<Fundraising> Fundraisings { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Donation> Donations { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Fundraising>(entity =>
            {
                entity.Property(f => f.GoalAmount)
                    .HasPrecision(18, 2);

                entity.Property(f => f.RaisedAmount)
                    .HasPrecision(18, 2);
            });
        }

    }
}
