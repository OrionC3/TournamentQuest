using TournoiEchecs.BLL.Exceptions.Tournament;
using TournoiEchecs.DAL.Reopsitories;
using TournoiEchecs.DL.Entities;

namespace TournoiEchecs.BLL.Services
{
    public class TournamentService
    {
        private TournamentRepository _tournamentRepository;
        
        public TournamentService(TournamentRepository tournamentRepository)
        {
            _tournamentRepository = tournamentRepository;
        }
        public void Add(Tournament t)
        {
            if (t.MinPlayers > t.MaxPlayers || t.MinPlayers < 2)
            {
                throw new PlayersNumberExeption("Invalid number of players");
            }
            if ((t.MinElo is not null && t.MaxElo is not null) && t.MinElo > t.MaxElo)
            {
                throw new EloException("Min elo cannot be higher than max elo");
            }
            if(t.MinElo > 3000 || t.MaxElo > 3000 || t.MinElo < 0 || t.MaxElo < 0)
            {
                throw new EloException("Elo value out of range (0 - 3000)");
            }

            if((t.RegistrationEndDate - DateTime.Now).Days <= t.MinPlayers)
            {
                throw new RegistrationDateException("Registration limit date too soon");
            }
            _tournamentRepository.AddWithCategories(t);
        }
    }
}
