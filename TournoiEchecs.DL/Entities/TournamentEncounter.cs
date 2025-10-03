namespace TournoiEchecs.DL.Entities
{
    public class TournamentEncounter
    {
        public int Id { get; set; }
        public int Tournament_Id { get; set; } 
        public int Round {  get; set; }
        public int User1Id { get; set; }
        public int User2Id { get; set; }
        public byte? Winner { get; set; }
    }
}
