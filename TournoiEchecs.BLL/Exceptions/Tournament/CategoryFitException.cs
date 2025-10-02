
namespace TournoiEchecs.BLL.Exceptions.Tournament
{
    internal class CategoryFitException : TournamentException
    {
        public CategoryFitException()
        {
        }

        public CategoryFitException(string? message) : base(message)
        {
        }

        public CategoryFitException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
