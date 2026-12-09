using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.Tests.UnitTests
{
    public class TournamentServiceTests
    {
        [Fact]
        public async Task RegisterPlayerAsync_ExistingPlayer_ReturnsSuccess()
        {
            // Arrange 
            var mockTournamentRepository = new Mock<ITournamentRepository>();
            var mockPlayerRepository = new Mock<IPlayerRepository>();

            var tournament = new Tournament { Id = 1, Name = "UK Championship" };
            var player = new Player { Id = 1, FirstName = "Ronnie", LastName = "O'Sullivan", Email = "ronnie@test.se" };

            mockTournamentRepository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(tournament);

            mockPlayerRepository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(player);

            var tournamentService = new TournamentService(mockTournamentRepository.Object, mockPlayerRepository.Object);

            // Act
            var result = await tournamentService.RegisterPlayerAsync(1, 1);

            // Assert
            Assert.Equal(RegistrationResult.Success, result);

            mockTournamentRepository.Verify(r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Once);
        }


        [Fact]
        public async Task RegisterPlayerAsync_NonExistingPlayer_ReturnsPlayerNotFound()
        {
            // Arrange 
            var mockTournamentRepository = new Mock<ITournamentRepository>();
            var mockPlayerRepository = new Mock<IPlayerRepository>();

            var tournament = new Tournament { Id = 1, Name = "UK Championship" };

            mockTournamentRepository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(tournament);

            mockPlayerRepository.Setup(r => r.GetByIdAsync(999))
    .ReturnsAsync((Player?)null);

            var tournamentService = new TournamentService(mockTournamentRepository.Object, mockPlayerRepository.Object);

            // Act
            var result = await tournamentService.RegisterPlayerAsync(1, 999);

            // Assert
            Assert.Equal(RegistrationResult.PlayerNotFound, result);

            mockTournamentRepository.Verify(r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Never);
        }

        [Fact]
        public async Task RegisterPlayerAsync_PlayerAlreadyRegistered_ReturnsAlreadyRegistered()
        {
            // Arrange
            var mockTournamentRepository = new Mock<ITournamentRepository>();
            var mockPlayerRepository = new Mock<IPlayerRepository>();

            var tournament = new Tournament { Id = 1, Name = "UK Championship" };
            var player = new Player { Id = 1, FirstName = "Ronnie", LastName = "O'Sullivan", Email = "ronnie@test.se" };

            mockTournamentRepository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(tournament);

            mockPlayerRepository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(player);

            mockTournamentRepository.Setup(r => r.IsPlayerRegisteredAsync(1, 1))
                .ReturnsAsync(true);

            var tournamentService = new TournamentService(mockTournamentRepository.Object, mockPlayerRepository.Object);

            // Act
            var result = await tournamentService.RegisterPlayerAsync(1, 1);

            // Assert
            Assert.Equal(RegistrationResult.AlreadyRegistered, result);

            mockTournamentRepository.Verify(r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Never);
        }

        [Fact]
        public async Task RegisterPlayerAsync_TournamentFull_ReturnsTournamentFull()
        {
            // Arrange
            var mockTournamentRepository = new Mock<ITournamentRepository>();
            var mockPlayerRepository = new Mock<IPlayerRepository>();

            var tournament = new Tournament { Id = 1, Name = "UK Championship" };
            var player = new Player { Id = 1, FirstName = "Ronnie", LastName = "O'Sullivan", Email = "ronnie@test.se" };

            mockTournamentRepository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(tournament);

            mockPlayerRepository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(player);

            mockTournamentRepository.Setup(r => r.IsPlayerRegisteredAsync(1, 1))
                .ReturnsAsync(false);

            mockTournamentRepository.Setup(r => r.GetRegistrationCountAsync(1))
                .ReturnsAsync(16);

            var tournamentService = new TournamentService(mockTournamentRepository.Object, mockPlayerRepository.Object);

            // Act
            var result = await tournamentService.RegisterPlayerAsync(1, 1);

            // Assert
            Assert.Equal(RegistrationResult.TournamentFull, result);

            mockTournamentRepository.Verify(r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Never);
        }

        [Fact]
        public async Task RegisterPlayerAsync_FifteenRegistered_ReturnsSuccess()
        {
            // Arrange
            var mockTournamentRepository = new Mock<ITournamentRepository>();
            var mockPlayerRepository = new Mock<IPlayerRepository>();

            var tournament = new Tournament { Id = 1, Name = "UK Championship" };
            var player = new Player { Id = 1, FirstName = "Ronnie", LastName = "O'Sullivan", Email = "ronnie@test.se" };

            mockTournamentRepository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(tournament);

            mockPlayerRepository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(player);

            mockTournamentRepository.Setup(r => r.IsPlayerRegisteredAsync(1, 1))
                .ReturnsAsync(false);

            mockTournamentRepository.Setup(r => r.GetRegistrationCountAsync(1))
                .ReturnsAsync(15);

            var tournamentService = new TournamentService(mockTournamentRepository.Object, mockPlayerRepository.Object);

            // Act
            var result = await tournamentService.RegisterPlayerAsync(1, 1);

            // Assert
            Assert.Equal(RegistrationResult.Success, result);

            mockTournamentRepository.Verify(r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()), Times.Once);
        }

        [Fact]
        public async Task GetPlayersAsync_PlayersRegistered_ReturnsPlayers()
        {
            // Arrange
            var mockTournamentRepository = new Mock<ITournamentRepository>();
            var mockPlayerRepository = new Mock<IPlayerRepository>();

            var players = new List<Player>
            {
            new Player { Id = 1, FirstName = "Ronnie", LastName = "O'Sullivan", Email = "ronnie@test.se" },
            new Player { Id = 2, FirstName = "Judd", LastName = "Trump", Email = "judd@test.se" }
            };

            mockTournamentRepository.Setup(r => r.GetPlayersAsync(1))
            .ReturnsAsync(players);

            var tournamentService = new TournamentService(mockTournamentRepository.Object, mockPlayerRepository.Object);

            // Act
            var result = await tournamentService.GetPlayersAsync(1);

            // Assert
            Assert.Equal(2, result.Count);
            Assert.Contains(result, p => p.Email == "ronnie@test.se");
            Assert.Contains(result, p => p.Email == "judd@test.se");
        }

        [Fact]
        public async Task GetPlayersAsync_NoPlayersRegistered_ReturnsEmptyList()
        {
            // Arrange
            var mockTournamentRepository = new Mock<ITournamentRepository>();
            var mockPlayerRepository = new Mock<IPlayerRepository>();

            var emptyPlayers = new List<Player>();

            mockTournamentRepository.Setup(r => r.GetPlayersAsync(1))
                .ReturnsAsync(emptyPlayers);

            var tournamentService = new TournamentService(mockTournamentRepository.Object, mockPlayerRepository.Object);

            // Act
            var result = await tournamentService.GetPlayersAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }


        [Theory]
        [InlineData(6)]
        [InlineData(7)]
        [InlineData(9)]
        public async Task DrawMatchesAsync_InvalidPlayerCount_ThrowsInvalidOperationException(int playerCount)
        {
            // Arrange
            var mockTournamentRepository = new Mock<ITournamentRepository>();
            var mockPlayerRepository = new Mock<IPlayerRepository>();

            mockTournamentRepository.Setup(r => r.GetPlayersAsync(1))
                .ReturnsAsync(CreatePlayers(playerCount));

            var tournamentService = new TournamentService(mockTournamentRepository.Object, mockPlayerRepository.Object);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => tournamentService.DrawMatchesAsync(1));

            mockTournamentRepository.Verify(r => r.AddMatchesAsync(It.IsAny<List<SnookerTournamentAPI.Models.Match>>()), Times.Never);
        }

        [Theory]
        [InlineData(8)]
        [InlineData(10)]
        [InlineData(16)]
        public async Task DrawMatchesAsync_ValidPlayerCount_ReturnsHalfAsManyMatches(int playerCount)
        {
            // Arrange
            var mockTournamentRepository = new Mock<ITournamentRepository>();
            var mockPlayerRepository = new Mock<IPlayerRepository>();

            mockTournamentRepository.Setup(r => r.GetPlayersAsync(1))
                .ReturnsAsync(CreatePlayers(playerCount));

            var tournamentService = new TournamentService(mockTournamentRepository.Object, mockPlayerRepository.Object);

            // Act
            var result = await tournamentService.DrawMatchesAsync(1);

            // Assert
            Assert.Equal(playerCount / 2, result.Count);

            mockTournamentRepository.Verify(r => r.AddMatchesAsync(It.IsAny<List<SnookerTournamentAPI.Models.Match>>()), Times.Once);
        }

        [Theory]
        [InlineData(8)]
        [InlineData(10)]
        [InlineData(16)]
        public async Task DrawMatchesAsync_ValidPlayerCount_EachPlayerAppearsExactlyOnce(int playerCount)
        {
            // Arrange
            var mockTournamentRepository = new Mock<ITournamentRepository>();
            var mockPlayerRepository = new Mock<IPlayerRepository>();

            mockTournamentRepository.Setup(r => r.GetPlayersAsync(1))
                .ReturnsAsync(CreatePlayers(playerCount));

            var tournamentServiceService = new TournamentService(mockTournamentRepository.Object, mockPlayerRepository.Object);

            var expectedPlayerIds = Enumerable.Range(1, playerCount).ToList();

            // Act
            var result = await tournamentServiceService.DrawMatchesAsync(1);

            // Assert
            var actualPlayerIds = result
                .SelectMany(m => new[] { m.Player1Id, m.Player2Id })
                .OrderBy(id => id)
                .ToList();

            Assert.Equal(expectedPlayerIds, actualPlayerIds);
        }

        private static List<Player> CreatePlayers(int count)
        {
            var players = new List<Player>();

            for (int i = 1; i <= count; i++)
            {
                players.Add(new Player { Id = i, FirstName = $"Player {i}", LastName = $"Last Name {i}", Email = $"player{i}@test.se" });
            }

            return players;
        }
    }
}