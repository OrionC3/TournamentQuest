using System.ComponentModel;
using TournoiEchecs.DL.Enums;
using TournoiEchecs.Models.Categories;
using TournoiEchecs.Models.TournamentEncounters;
using TournoiEchecs.Models.Users;

namespace TournoiEchecs.Models.Tournaments
{
    public class TournamentDetailsDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Location { get; set; } = null!;

        [DisplayName("Registered Players ")]
        public int RegisteredNumber { get; set; }
        [DisplayName("Minimum number of players")]       
        public StatusEnum Status { get; set; }
        public int CurrentRound { get; set; }
        public List<UserPlayerDto> Players { get; set; } = null!;
        public List<TournamentEncounterDto> Encounters { get; set; } = null!;  
    }
}
