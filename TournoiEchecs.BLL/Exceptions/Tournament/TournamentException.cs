namespace TournoiEchecs.BLL.Exceptions.Tournament
{
    public abstract class TournamentException : Exception
    {
        public TournamentException()
        {
        }

        public TournamentException(string? message) : base(message)
        {
        }

        public TournamentException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
