using TournoiEchecs.DL.Entities;
using TournoiEchecs.Models.Tournaments;

namespace TournoiEchecs.Mappers
{
    public static class TournamentMapper
    {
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
