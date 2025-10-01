using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TournoiEchecs.Models.Tournaments
{
    public class TournamentFormDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;
        [Required]
        [MaxLength(255)]
        public string Location { get; set; } = null!;
        [Required]
        [DisplayName("Minimum number of players")]
        public int MinPlayers { get; set; }
        [Required]
        [DisplayName("Maximum number of players")]
        public int MaxPlayers { get; set; }
        [DisplayName("Maximum ELO")]
        public int? MinElo { get; set; }
        [DisplayName("Maximum ELO")]
        public int? MaxElo { get; set; }
        [Required]
        [DisplayName("Women only ?")]
        public bool WomenOnly { get; set; }
        [Required]
        [DisplayName("End of Registration")]
        [DataType(DataType.Date)]
        public DateTime RegistrationEndDate { get; set; }
        //public int[] CategoryIds { get; set; }   

        public List<CategoryDto> Categories { get; set; }
    }
}
