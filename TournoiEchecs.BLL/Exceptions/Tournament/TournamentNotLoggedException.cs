
namespace TournoiEchecs.BLL.Exceptions.Tournament
{
    internal class TournamentNotLoggedException : TournamentException
    {
        public TournamentNotLoggedException()
        {
        }

        public TournamentNotLoggedException(string? message) : base(message)
        {
        }

        public TournamentNotLoggedException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
