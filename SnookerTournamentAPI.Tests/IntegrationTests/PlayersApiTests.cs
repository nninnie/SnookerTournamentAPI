using System.Net;
using System.Net.Http.Json;
using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Tests.IntegrationTests
{
    public class PlayersApiTests : IClassFixture<TestWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public PlayersApiTests(TestWebApplicationFactory factory)
        {
            factory.ResetDatabase();
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task PostPlayer_NewPlayer_ReturnsCreated()
        {
            // Arrange
            var newPlayer = new Player { FirstName = "Ronnie", LastName = "O'Sullivan", Email = "ronnie@test.se" };

            // Act
            var response = await _client.PostAsJsonAsync("/api/players", newPlayer);

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task PostPlayer_DuplicateEmail_ReturnsConflict()
        {
            // Arrange
            var player1 = new Player
            {
                FirstName = "Ronnie",
                LastName = "O'Sullivan",
                Email = "ronnie@test.se"
            };
            await _client.PostAsJsonAsync("/api/players", player1);
            // Act
            var response = await _client.PostAsJsonAsync("/api/players", player1);

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }
    }
}
