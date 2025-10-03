namespace TournoiEchecs.BLL.Exceptions.Tournament
{
    internal class TournamentUnfinishedRoundException : TournamentException
    {
        public TournamentUnfinishedRoundException()
        {
        }

        public TournamentUnfinishedRoundException(string? message) : base(message)
        {
        }

        public TournamentUnfinishedRoundException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
