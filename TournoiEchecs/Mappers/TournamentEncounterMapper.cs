using TournoiEchecs.DL.Entities;
using TournoiEchecs.Models.TournamentEncounters;

namespace TournoiEchecs.Mappers
{
    public static class TournamentEncounterMapper
    {
        public static TournamentEncounterDto ToTournamentEncounterDto(this TournamentEncounter e)
        {
            return new()
            {
                Id = e.Id,
                Tournament_Id = e.Tournament_Id,
                Round = e.Round,
                User1Id = e.User1Id,
                User2Id = e.User2Id,
                Winner = e.Winner,
            };
        }
    }
}
