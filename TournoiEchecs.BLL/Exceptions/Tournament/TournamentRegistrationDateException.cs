namespace TournoiEchecs.BLL.Exceptions.Tournament
{
    public class TournamentRegistrationDateException : TournamentException
    {
        public TournamentRegistrationDateException()
        {
        }

        public TournamentRegistrationDateException(string? message) : base(message)
        {
        }

        public TournamentRegistrationDateException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
