using System.Security.Claims;
using TournoiEchecs.BLL.Exceptions.Tournament;
using TournoiEchecs.DAL.Reopsitories;
using TournoiEchecs.DL.Entities;

namespace TournoiEchecs.BLL.Services
{
    public class TournamentService
    {
        private TournamentRepository _tournamentRepository;
        private UserRepository _userRepository;
        
        public TournamentService(TournamentRepository tournamentRepository, UserRepository userRepository)
        {
            _tournamentRepository = tournamentRepository;
            _userRepository = userRepository;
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

        public void Register(int? userId, int tournamentId)
        {
            if(userId is null)
            {
                throw new NotLoggedException("You need to be logged in for this action.");
            }

            Tournament? t = _tournamentRepository.GetOneByIdWithCategories(tournamentId);
            User u = _userRepository.GetOneById((int)userId);
            string userCatName;

            int age = DateTime.Now.Year - u.BirthDate.Year;
            age -= Convert.ToInt32(DateTime.Now < u.BirthDate.AddYears(age));

            if (age < 18)
            {
                userCatName = "Junior";
            }
            else if (age >= 18 && age < 60)
            {
                userCatName = "Senior";
            }
            else
            {
                userCatName = "Veteran";
            }



            if (t is null)
            {
                throw new NullTournamentException($"Tournament with id {tournamentId} does not exist.");
            }

            if (t.Status != DL.Enums.StatusEnum.WaitingPlayers || t.RegisteredNumber == t.MaxPlayers)
            {
                throw new PlayersNumberExeption("Tournament does not accept players.");
            }

            if (t.RegistrationEndDate <= DateTime.Now)
            {
                throw new RegistrationDateException("Registration are closed.");
            }

            if (t.Categories.FirstOrDefault(c => c.CategoryName == userCatName) is null)
            {
                throw new CategoryFitException("You does not fit in tournament category/categories.");
            }

            if((t.MinElo is not null && u.Elo < t.MinElo) || (t.MaxElo is not null && u.Elo > t.MaxElo))
            {
                throw new EloException("Your ELO is not in the range !");
            }

            if(_tournamentRepository.IsUserRegistered(tournamentId, u.Id))
            {
                throw new AlreadyRegisteredException("You are already registered for this tournament.");
            }

            
            _tournamentRepository.RegisterUser(tournamentId,u.Id);
            t.RegisteredNumber += 1;
            _tournamentRepository.Update(t);
            
        }

        public Tournament GetById(int id)
        {
            return _tournamentRepository.GetOneById(id);
        }
    }
}
