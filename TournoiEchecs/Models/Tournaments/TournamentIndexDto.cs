using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using TournoiEchecs.DL.Enums;
using TournoiEchecs.Models.Categories;

namespace TournoiEchecs.Models.Tournaments
{
    public class TournamentIndexDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Location { get; set; } = null!;
        [DisplayName("Registered Players ")]
        public int RegisteredNumber { get; set; }
        [DisplayName("Minimum number of players")]
        public int MinPlayers { get; set; }
        [DisplayName("Maximum number of players")]
        public int MaxPlayers { get; set; }
        [DisplayName("Minimum ELO")]
        public int? MinElo { get; set; }
        [DisplayName("Maximum ELO")]
        public int? MaxElo { get; set; }
        public StatusEnum Status { get; set; }
        public int CurrentRound { get; set; }
        [DisplayName("Women only ?")]
        public bool WomenOnly { get; set; }
        [DisplayName("End of Registration")]
        public DateTime RegistrationEndDate { get; set; }
        public List<CategoryDto> Categories { get; set; }
    }
}
