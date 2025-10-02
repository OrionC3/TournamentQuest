namespace TournoiEchecs.BLL.Exceptions.Tournament
{
    public class TournamentPlayersNumberExeption : TournamentException
    {
        public TournamentPlayersNumberExeption()
        {
        }

        public TournamentPlayersNumberExeption(string? message) : base(message)
        {
        }

        public TournamentPlayersNumberExeption(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
