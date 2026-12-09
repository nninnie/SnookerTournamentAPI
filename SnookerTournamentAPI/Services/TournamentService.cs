using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;

namespace SnookerTournamentAPI.Services
{
    public class TournamentService : ITournamentService
    {
        private readonly ITournamentRepository _tournamentRepository;
        private readonly IPlayerRepository _playerRepository;
        private const int MaxParticipants = 16;

        private const int MinParticipantsForDraw = 8;

        public TournamentService(ITournamentRepository tournamentRepository,
        IPlayerRepository playerRepository)
        {
            _tournamentRepository = tournamentRepository;
            _playerRepository = playerRepository;
        }

        public async Task<List<Tournament>> GetAllAsync()
        {
            return await _tournamentRepository.GetAllAsync();
        }

        public async Task<Tournament?> GetByIdAsync(int id)
        {
            return await _tournamentRepository.GetByIdAsync(id);
        }

        public async Task<RegistrationResult> RegisterPlayerAsync(
            int tournamentId, int playerId)
        {
            var tournament =
                await _tournamentRepository.GetByIdAsync(tournamentId);

            if (tournament is null)
                return RegistrationResult.TournamentNotFound;

            var player =
                await _playerRepository.GetByIdAsync(playerId);

            if (player is null)
                return RegistrationResult.PlayerNotFound;

            var isAlreadyRegistered = await _tournamentRepository.IsPlayerRegisteredAsync(tournamentId, playerId);
            if (isAlreadyRegistered)
                return RegistrationResult.AlreadyRegistered;

            var registrationCount = await _tournamentRepository.GetRegistrationCountAsync(tournamentId);
            if (registrationCount >= MaxParticipants)
                return RegistrationResult.TournamentFull;

            var registration = new TournamentRegistration
            {
                TournamentId = tournamentId,
                PlayerId = playerId
            };

            await _tournamentRepository.AddRegistrationAsync(registration);

            return RegistrationResult.Success;
        }

        public async Task<List<Player>> GetPlayersAsync(int tournamentId)
        {
            return await _tournamentRepository.GetPlayersAsync(tournamentId);
        }

        public async Task<List<Match>> DrawMatchesAsync(int tournamentId)
        {
            var players = await _tournamentRepository
                .GetPlayersAsync(tournamentId);

            // Skapa lottningen
            // Vad händer om någon försöker lotta sju spelare?
            var matches = CreateDraw(tournamentId, players);

            await _tournamentRepository.AddMatchesAsync(matches);

            return matches;           
        }

        private List<Match> CreateDraw(int tournamentId, List<Player> players)
        {
            // TODO KRAV-07:
            // Slumpa och para ihop spelarna.
            // Varje spelare får förekomma en gång.

            if (players.Count < MinParticipantsForDraw || players.Count % 2 != 0)
            {
                throw new InvalidOperationException("Tournament must have at least 8 players and an even number of players.");
            }

            throw new NotImplementedException();
        }
    }
}
