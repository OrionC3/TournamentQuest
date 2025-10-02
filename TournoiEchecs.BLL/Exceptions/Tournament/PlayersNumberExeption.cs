namespace TournoiEchecs.BLL.Exceptions.Tournament
{
    public class PlayersNumberExeption : TournamentException
    {
        public PlayersNumberExeption()
        {
        }

        public PlayersNumberExeption(string? message) : base(message)
        {
        }

        public PlayersNumberExeption(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
