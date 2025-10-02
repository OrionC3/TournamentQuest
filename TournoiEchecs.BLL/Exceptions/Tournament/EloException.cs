
namespace TournoiEchecs.BLL.Exceptions.Tournament
{
    public class EloException : TournamentException
    {
        public EloException()
        {
        }

        public EloException(string? message) : base(message)
        {
        }

        public EloException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
