
namespace TournoiEchecs.BLL.Exceptions.Tournament
{
    internal class TournamentGenderException : TournamentException
    {
        public TournamentGenderException()
        {
        }

        public TournamentGenderException(string? message) : base(message)
        {
        }

        public TournamentGenderException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
