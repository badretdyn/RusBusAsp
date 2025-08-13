using Microsoft.EntityFrameworkCore;
using RusBusDb.Entities;

namespace RusBusDb
{
    public class RusBusContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        public DbSet<Bus> Buses { get; set; }

        public DbSet<City> Cities { get; set; }

        public DbSet<Trip> Trips { get; set; }

        public DbSet<Ticket> Tickets { get; set; }

        public RusBusContext(DbContextOptions<RusBusContext> options)
        : base(options)
        {
            //Database.EnsureDeleted();
            Database.EnsureCreated();
        }

        //private string connectionString =
        //    "Host=localhost;" +
        //    "Port=5432;" +
        //    "Database=rusbusdb2;" +
        //    "Username=postgres;" +
        //    "Password=123456;";
        //public RusBusContext()
        //{
        //    //Database.EnsureDeleted();
        //    Database.EnsureCreated();
        //}

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseNpgsql(connectionString);
        //}
    }
}
