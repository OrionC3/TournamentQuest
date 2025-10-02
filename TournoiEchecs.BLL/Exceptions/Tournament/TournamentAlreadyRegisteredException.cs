
namespace TournoiEchecs.BLL.Exceptions.Tournament
{
    internal class TournamentAlreadyRegisteredException : TournamentException
    {
        public TournamentAlreadyRegisteredException()
        {
        }

        public TournamentAlreadyRegisteredException(string? message) : base(message)
        {
        }

        public TournamentAlreadyRegisteredException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
