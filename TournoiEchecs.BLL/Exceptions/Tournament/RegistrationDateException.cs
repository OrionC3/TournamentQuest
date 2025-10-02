namespace TournoiEchecs.BLL.Exceptions.Tournament
{
    public class RegistrationDateException : TournamentException
    {
        public RegistrationDateException()
        {
        }

        public RegistrationDateException(string? message) : base(message)
        {
        }

        public RegistrationDateException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
