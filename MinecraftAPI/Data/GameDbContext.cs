using Microsoft.EntityFrameworkCore;
using MinecraftAPI.Models;

namespace MinecraftAPI.Data
{
    public class GameDbContext : DbContext
    {
        public GameDbContext(DbContextOptions<GameDbContext> options)
            : base(options)
        {
        }

        public DbSet<GameMode> GameModes { get; set; }
        public DbSet<Player> Players { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<TransactionHistory> Transactions { get; set; }
    }
}
