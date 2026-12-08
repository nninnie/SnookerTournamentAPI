using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;
using System.Numerics;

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
            mockRepository.Verify(r=> r.AddAsync(player), Times.Once);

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
    }
}