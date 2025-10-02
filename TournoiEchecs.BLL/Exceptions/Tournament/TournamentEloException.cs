
namespace TournoiEchecs.BLL.Exceptions.Tournament
{
    public class TournamentEloException : TournamentException
    {
        public TournamentEloException()
        {
        }

        public TournamentEloException(string? message) : base(message)
        {
        }

        public TournamentEloException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
