
namespace TournoiEchecs.BLL.Exceptions.Tournament
{
    public class NullTournamentException : TournamentException
    {
        public NullTournamentException()
        {
        }

        public NullTournamentException(string? message) : base(message)
        {
        }

        public NullTournamentException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
