
namespace TournoiEchecs.BLL.Exceptions.Tournament
{
    internal class NotLoggedException : TournamentException
    {
        public NotLoggedException()
        {
        }

        public NotLoggedException(string? message) : base(message)
        {
        }

        public NotLoggedException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
