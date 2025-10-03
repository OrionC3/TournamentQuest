
namespace TournoiEchecs.BLL.Exceptions.Tournament
{
    internal class TournamentStatusException : TournamentException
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
