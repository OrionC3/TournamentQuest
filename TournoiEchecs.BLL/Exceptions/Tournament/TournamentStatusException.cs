
namespace TournoiEchecs.BLL.Exceptions.Tournament
{
    public class TournamentStatusException : TournamentException
    {
        public TournamentStatusException()
        {
        }

        public TournamentStatusException(string? message) : base(message)
        {
        }

        public TournamentStatusException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
