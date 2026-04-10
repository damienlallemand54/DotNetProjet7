using P7CreateRestApi.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace P7CreateRestApi.Data
{
    public class LocalDbContext : IdentityDbContext<User, IdentityRole<int>, int>
    {
        public LocalDbContext(DbContextOptions<LocalDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<BidList>(entity =>
            {
                entity.HasKey(e => e.BidListId);
                entity.Property(e => e.Account).IsRequired();
                entity.Property(e => e.BidType).IsRequired();
            });

            builder.Entity<Trade>(entity =>
            {
                entity.HasKey(e => e.TradeId);
                entity.Property(e => e.Account).IsRequired();
                entity.Property(e => e.AccountType).IsRequired();
            });

            builder.Entity<CurvePoint>(entity =>
            {
                entity.HasKey(e => e.Id);
            });

            builder.Entity<Rating>(entity =>
            {
                entity.HasKey(e => e.Id);
            });

            builder.Entity<RuleName>(entity =>
            {
                entity.HasKey(e => e.Id);
            });

            builder.Entity<User>(entity =>
            {
                entity.Property(e => e.Fullname).IsRequired();
                entity.Property(e => e.Role).IsRequired();
            });
        }

        public DbSet<BidList> BidLists { get; set; }
        public DbSet<Trade> Trades { get; set; }
        public DbSet<CurvePoint> CurvePoints { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<RuleName> RuleNames { get; set; }
    }
}