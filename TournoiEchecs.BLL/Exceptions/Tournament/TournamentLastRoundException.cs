
namespace TournoiEchecs.BLL.Exceptions.Tournament
{
    public class TournamentLastRoundException : TournamentException
    {
        public TournamentLastRoundException()
        {
        }

        public TournamentLastRoundException(string? message) : base(message)
        {
        }

        public TournamentLastRoundException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
