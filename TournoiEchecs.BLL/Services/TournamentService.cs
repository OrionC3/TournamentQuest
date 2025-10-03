using System.Runtime.InteropServices;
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
            if (t.MinPlayers > t.MaxPlayers || t.MinPlayers < 2 || t.MaxPlayers > 32 || t.MinPlayers%2 == 1 || t.MaxPlayers%2 == 1)
            {
                throw new TournamentPlayersNumberExeption("Invalid number of players");
            }
            if ((t.MinElo is not null && t.MaxElo is not null) && t.MinElo > t.MaxElo)
            {
                throw new TournamentEloException("Min elo cannot be higher than max elo");
            }
            if(t.MinElo > 3000 || t.MaxElo > 3000 || t.MinElo < 0 || t.MaxElo < 0)
            {
                throw new TournamentEloException("Elo value out of range (0 - 3000)");
            }

            if((t.RegistrationEndDate - DateTime.Now).Days <= t.MinPlayers)
            {
                throw new TournamentRegistrationDateException("Registration limit date too soon");
            }
            _tournamentRepository.AddWithCategories(t);
        }


        public void Delete(int id)
        {
            Tournament? tournament = _tournamentRepository.GetOneById(id);
            if(tournament == null)
            {
                throw new Exception($"Tournament with Id : {id} doesn't exist !");
            }
            _tournamentRepository.DeleteById(id);
        }
        public List<Tournament> GetAll()
        {
            return _tournamentRepository.GetAll();
        }

        public Tournament GetById(int id)
        {
            return _tournamentRepository.GetOneById(id);
        }

        public void Register(int? userId, int tournamentId)
        {
            if(userId is null)
            {
                throw new TournamentNotLoggedException("You need to be logged in for this action.");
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
            if(t.Status != DL.Enums.StatusEnum.WaitingPlayers)
            {
                throw new TournamentStatusException($"This tournament status is {t.Status.ToString()}, thus it does not accept new players.");
            }

            if (t.RegisteredNumber == t.MaxPlayers)
            {
                throw new TournamentPlayersNumberExeption("Tournament does not accept more players.");
            }

            if (t.RegistrationEndDate <= DateTime.Now)
            {
                throw new TournamentRegistrationDateException("Registration are closed.");
            }

            if (t.Categories.FirstOrDefault(c => c.CategoryName == userCatName) is null)
            {
                throw new TournamentCategoryFitException("You does not fit in tournament category/categories.");
            }
            if(t.WomenOnly && u.Gender != DL.Enums.Gender.Female)
            {
                throw new TournamentGenderException("This tournament is reserved for women.");
            }
            if((t.MinElo is not null && u.Elo < t.MinElo) || (t.MaxElo is not null && u.Elo > t.MaxElo))
            {
                throw new TournamentEloException("Your ELO is not in the range !");
            }

            if(_tournamentRepository.IsUserRegistered(tournamentId, u.Id))
            {
                throw new TournamentAlreadyRegisteredException("You are already registered for this tournament.");
            }

            
            _tournamentRepository.RegisterUser(tournamentId,u.Id);
            t.RegisteredNumber++;
            _tournamentRepository.Update(t);
            
        }
        public void Unregister(int? userId, int tournamentId)
        {
            if (userId is null)
            {
                throw new TournamentNotLoggedException("You need to be logged in for this action.");
            }
            if (!_tournamentRepository.ExistsById(tournamentId))
            {
                throw new NullTournamentException($"Tournament with id {tournamentId} does not exist.");
            }
            if (!_tournamentRepository.IsUserRegistered(tournamentId, (int)userId))
            {
                throw new TournamentAlreadyRegisteredException("You are not registered for this tournament.");
            }

            Tournament t = _tournamentRepository.GetOneById(tournamentId);
            if(t.Status != DL.Enums.StatusEnum.WaitingPlayers)
            {
                throw new TournamentStatusException($"This tournament status is {t.Status.ToString()}, which does not allow to unregister.");
            }

            _tournamentRepository.UnregisterUser((int)userId, tournamentId);
            t.RegisteredNumber--;
            _tournamentRepository.Update(t);
        }

        public Tournament GetById(int id)
        {
            return _tournamentRepository.GetOneById(id);
        }

    }
}
