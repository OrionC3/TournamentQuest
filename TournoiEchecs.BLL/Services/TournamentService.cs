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
            if (t.MinPlayers > t.MaxPlayers)
            {
                throw new Exception("Invalid number of players");
            }
            if (t.MinElo > t.MaxElo)
            {
                throw new Exception("Invalid ELO values");
            }

            if((t.RegistrationEndDate - DateTime.Now).Days <= t.MinPlayers)
            {
                throw new Exception("Registration limit date too soon");
            }


            _tournamentRepository.Add(t);
        }
    }
}
