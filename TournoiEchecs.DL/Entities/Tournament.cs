using TournoiEchecs.DL.Enums;

namespace TournoiEchecs.DL.Entities
{
    public class Tournament
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Location { get; set; } = null!;
        public int RegisteredNumber { get; set; }
        public int MinPlayers { get; set; }
        public int MaxPlayers { get; set; }
        public int? MinElo { get; set; } = null;
        public int? MaxElo { get; set; } = null;
        public StatusEnum Status { get; set; }
        public int CurrentRound { get; set; }
        public bool WomenOnly { get; set; }
        public List<int> CategoriesId { get; set; }
        public List<Category> Categories { get; set; }
        public DateTime RegistrationEndDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdateDate { get; set; }
    }
}