using Microsoft.EntityFrameworkCore;
using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Data
{
    public static class DataInitializer
    {
        public static async Task InitializeAsync(
       ApplicationDbContext context)
        {
            // Migrationerna är skrivna för SQL Server. Testdatabasen (SQLite) byggs direkt från modellerna.
            if (context.Database.IsSqlServer())
                await context.Database.MigrateAsync();
            else
                await context.Database.EnsureCreatedAsync();

            // Seed spelare om tabellen är tom
            if (!await context.Players.AnyAsync())
            {
                var players = new List<Player>
            {
                new() { FirstName = "Ronnie", LastName = "O'Sullivan", Email = "ronnie@example.com" },
                new() { FirstName = "Judd", LastName = "Trump", Email = "judd@example.com" },
                new() { FirstName = "Mark", LastName = "Selby", Email = "selby@example.com" },
                new() { FirstName = "Neil", LastName = "Robertson", Email = "neil@example.com" },
                new() { FirstName = "John", LastName = "Higgins", Email = "john@example.com" },
                new() { FirstName = "Mark", LastName = "Williams", Email = "williams@example.com" },
                new() { FirstName = "Shaun", LastName = "Murphy", Email = "murphy@example.com" },
                new() { FirstName = "Kyren", LastName = "Wilson", Email = "kyren@example.com" },
                new() { FirstName = "Robert", LastName = "Johansson", Email = "robert@example.com" }
            };

                await context.Players.AddRangeAsync(players);
                await context.SaveChangesAsync();
            }

            // Seed turnering om tabellen är tom
            if (!await context.Tournaments.AnyAsync())
            {
                var tournament = new Tournament
                {
                    Name = "Karlstad Snooker Open"
                };

                context.Tournaments.Add(tournament);
                await context.SaveChangesAsync();
            }
        }
    }
}
