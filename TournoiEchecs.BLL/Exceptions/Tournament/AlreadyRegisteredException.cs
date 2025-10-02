
namespace TournoiEchecs.BLL.Exceptions.Tournament
{
    internal class AlreadyRegisteredException : TournamentException
    {
        public AlreadyRegisteredException()
        {
        }

        public AlreadyRegisteredException(string? message) : base(message)
        {
        }

        public AlreadyRegisteredException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
