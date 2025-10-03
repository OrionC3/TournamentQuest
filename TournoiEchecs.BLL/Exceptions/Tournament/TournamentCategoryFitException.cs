
namespace TournoiEchecs.BLL.Exceptions.Tournament
{
    public class TournamentCategoryFitException : TournamentException
    {
        public TournamentCategoryFitException()
        {
        }

        public TournamentCategoryFitException(string? message) : base(message)
        {
        }

        public TournamentCategoryFitException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
