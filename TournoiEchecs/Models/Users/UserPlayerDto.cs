namespace TournoiEchecs.Models.Users
{
    public class UserPlayerDto
    {
        public int Id { get; set; }
        public string Pseudo { get; set; }
        public int Wins { get; set; }
        public int Loses { get; set; }
        public int Draws { get; set; }
        public float Score
        {
            get
            {
                return Wins + ((float)Draws / 2);
            }
        }
        public int PlayedRounds
        {
            get
            {
                return Wins + Loses + Draws;
            }
        }
    }
}
