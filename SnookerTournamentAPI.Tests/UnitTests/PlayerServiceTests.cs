using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.Tests.UnitTests
{
    public class PlayerServiceTests
    {
        [Fact]
        public async Task CreateAsync_NewEmail_AddsPlayer()
        {
            // Arrange
            var mockRepository = new Mock<IPlayerRepository>();

            mockRepository.Setup(r => r.EmailExistsAsync("ronnie@test.se"))
            .ReturnsAsync(false);

            var playerService = new PlayerService(mockRepository.Object);

            var player = new Player
            {
                FirstName = "Ronnie",
                LastName = "O'Sullivan",
                Email = "ronnie@test.se"
            };

            // Act
            var result = await playerService.CreateAsync(player);

            // Assert
            Assert.Equal("ronnie@test.se", result.Email);
            mockRepository.Verify(r => r.AddAsync(player), Times.Once);

        }


        [Fact]
        public async Task CreateAsync_DuplicateEmail_ThrowsInvalidOperationException()
        {
            // Arrange
            var mockRepository = new Mock<IPlayerRepository>();

            mockRepository.Setup(r => r.EmailExistsAsync("ronnie@test.se"))
            .ReturnsAsync(true);

            var playerService = new PlayerService(mockRepository.Object);

            var player = new Player
            {
                FirstName = "Ronnie",
                LastName = "O'Sullivan",
                Email = "ronnie@test.se"
            };

            // Act 
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => playerService.CreateAsync(player));

            // Assert
            Assert.Equal("Email already exists.", exception.Message);
            mockRepository.Verify(r => r.AddAsync(player), Times.Never);

        }

        [Fact]
        public async Task GetAllAsync_PlayersExist_ReturnsAllPlayers()
        {
            // Arrange
            var mockRepository = new Mock<IPlayerRepository>();

            var players = new List<Player>
            {
                new Player { FirstName = "Ronnie", LastName = "O'Sullivan", Email = "ronnie@test.se" },
                new Player { FirstName = "Judd", LastName = "Trump", Email = "judd@test.se" }
            };

            mockRepository.Setup(r => r.GetAllAsync())
                .ReturnsAsync(players);
            var playerService = new PlayerService(mockRepository.Object);

            // Act
            var result = await playerService.GetAllAsync();

            // Assert
            Assert.Equal(2, result.Count());
            Assert.Contains(result, p => p.Email == "ronnie@test.se");
            Assert.Contains(result, p => p.Email == "judd@test.se");

        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsPlayer()
        {
            // Arrange
            var mockRepository = new Mock<IPlayerRepository>();

            var player = new Player
            {
                Id = 1,
                FirstName = "Ronnie",
                LastName = "O'Sullivan",
                Email = "ronnie@test.se"
            };

            mockRepository.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(player);
            var playerService = new PlayerService(mockRepository.Object);

            // Act
            var result = await playerService.GetByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("ronnie@test.se", result.Email);
        }

        [Fact]
        public async Task GetByIdAsync_NonExistingId_ReturnsNull()
        {
            // Arrange
            var mockRepository = new Mock<IPlayerRepository>();

            mockRepository.Setup(r => r.GetByIdAsync(999))
                .ReturnsAsync((Player?)null);

            var playerService = new PlayerService(mockRepository.Object);

            // Act
            var result = await playerService.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

    }
}