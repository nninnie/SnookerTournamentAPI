using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SnookerTournamentAPI.Data;
using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Tests.IntegrationTests
{
    public class TestWebApplicationFactory : WebApplicationFactory<SnookerTournamentAPI.Program>
    {
        private readonly SqliteConnection _connection = new SqliteConnection("DataSource=:memory:");

        public TestWebApplicationFactory()
        {
            _connection.Open();
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                var sqlServerOptions = services.Single(d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                services.Remove(sqlServerOptions);

                services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(_connection));
            });
        }

        public int ResetDatabase()
        {
            using var scope = Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            context.Matches.ExecuteDelete();
            context.TournamentRegistrations.ExecuteDelete();
            context.Players.ExecuteDelete();
            context.Tournaments.ExecuteDelete();

            var tournament = new Tournament { Name = "Test Open" };
            context.Tournaments.Add(tournament);
            context.SaveChanges();

            return tournament.Id;
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing)
            {
                _connection.Dispose();
            }
        }

    }
}