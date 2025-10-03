using TournoiEchecs.DL.Entities;
using TournoiEchecs.Models.Tournaments;

namespace TournoiEchecs.Mappers
{
    public static class TournamentMapper
    {
        public static TournamentIndexDto ToTournamentIndexDto(this Tournament t)
        {
            return new TournamentIndexDto()
            {
                Id = t.Id,
                Name = t.Name,
                Location = t.Location,
                RegisteredNumber = t.RegisteredNumber,
                MinPlayers = t.MinPlayers,
                MaxPlayers = t.MaxPlayers,
                MinElo = t.MinElo,
                MaxElo = t.MaxElo,
                Status = t.Status,
                WomenOnly = t.WomenOnly,
                RegistrationEndDate = t.RegistrationEndDate,
                CurrentRound = t.CurrentRound
            };
        }
        public static TournamentDetailsDto ToTournamentDetailsDto(this Tournament t)
        {
            return new TournamentDetailsDto()
            {
                Id = t.Id,
                Name = t.Name,
                Location = t.Location,
                RegisteredNumber = t.RegisteredNumber,
                MinPlayers = t.MinPlayers,
                MaxPlayers = t.MaxPlayers,
                MinElo = t.MinElo,
                MaxElo = t.MaxElo,
                Status = t.Status,
                WomenOnly = t.WomenOnly,
                RegistrationEndDate = t.RegistrationEndDate,
                CurrentRound = t.CurrentRound
            };
        }
        public static TournamentFormDto ToTournamentFormDto(this Tournament t)
        {
            return new TournamentFormDto()
            {
                Name = t.Name,
                Location = t.Location,
                MinPlayers = t.MinPlayers,
                MaxPlayers = t.MaxPlayers,
                MinElo = t.MinElo,
                MaxElo = t.MaxElo,
                WomenOnly = t.WomenOnly,
                RegistrationEndDate = t.RegistrationEndDate,
            };
        }

        public static Tournament ToTournament(this TournamentFormDto t)
        {
            return new Tournament()
            {
                Name = t.Name,
                Location = t.Location,
                MinPlayers = t.MinPlayers,
                MaxPlayers = t.MaxPlayers,
                MinElo = t.MinElo,
                MaxElo = t.MaxElo,
                WomenOnly = t.WomenOnly,
                RegistrationEndDate = t.RegistrationEndDate,
            };
        }
    }
}
