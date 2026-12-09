using System.Net;
using System.Net.Http.Json;
using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Tests.IntegrationTests
{
    public class TournamentsApiTests : IClassFixture<TestWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly int _tournamentId;

        public TournamentsApiTests(TestWebApplicationFactory factory)
        {
            _tournamentId = factory.ResetDatabase();
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task RegisterPlayer_ThenGetPlayers_PlayerIsInList()
        {
            // Arrange
            var newPlayer = new Player { FirstName = "Ronnie", LastName = "O'Sullivan", Email = "ronnie@test.se" };
            var createResponse = await _client.PostAsJsonAsync("/api/players", newPlayer);
            var createdPlayer = await createResponse.Content.ReadFromJsonAsync<Player>();

            // Act
            var registerResponse = await _client.PostAsJsonAsync($"/api/tournaments/{_tournamentId}/registrations", createdPlayer!.Id);
            var players = await _client.GetFromJsonAsync<List<Player>>($"/api/tournaments/{_tournamentId}/players");

            // Assert
            Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);
            Assert.Contains(players!, p => p.Email == "ronnie@test.se");
        }

        [Fact]
        public async Task RegisterPlayer_NonExistingPlayer_ReturnsNotFound()
        {
            // Arrange
            var nonExistingPlayerId = 999;

            // Act  
            var response = await _client.PostAsJsonAsync($"/api/tournaments/{_tournamentId}/registrations", nonExistingPlayerId);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task DrawMatches_NoPlayersRegistered_ReturnsBadRequest()
        {
            // Act
            var response = await _client.PostAsync($"/api/tournaments/{_tournamentId}/draw", null);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

    }
}