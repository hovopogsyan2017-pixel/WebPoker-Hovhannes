using Microsoft.EntityFrameworkCore;
using WebPoker.Models;
using WebPoker.DomainModels.ForDb;
using WebPoker.DomainModels.Enums;
namespace WebPoker.DataBaseContext
{
    public class PokerDbContext :DbContext
    {
        public DbSet<Player> Players => Set<Player>();
        public DbSet<PokerHand> PokerHands => Set<PokerHand>();
        public DbSet<PokerAction> PokerActions => Set<PokerAction>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Player>()
                .Property(p => p.Balance)
                .HasPrecision(18, 2)
                .IsConcurrencyToken();

            modelBuilder.Entity<PokerAction>()
                .HasKey(a => new { a.HandId, a.SequenceNumber });
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(Environment.GetEnvironmentVariable("WEBPOKER_SQL") ?? "Server=LENOVO\\MSSQLSERVER02;Database=PokerDbDev;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
