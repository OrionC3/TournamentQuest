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
            if (t.MinPlayers > t.MaxPlayers || t.MinPlayers < 2 || t.MaxPlayers > 32 || t.MinPlayers % 2 == 1 || t.MaxPlayers % 2 == 1)
            {
                throw new TournamentPlayersNumberExeption("Invalid number of players");
            }
            if ((t.MinElo is not null && t.MaxElo is not null) && t.MinElo > t.MaxElo)
            {
                throw new TournamentEloException("Min elo cannot be higher than max elo");
            }
            if (t.MinElo > 3000 || t.MaxElo > 3000 || t.MinElo < 0 || t.MaxElo < 0)
            {
                throw new TournamentEloException("Elo value out of range (0 - 3000)");
            }

            if ((t.RegistrationEndDate - DateTime.Now).Days <= t.MinPlayers)
            {
                throw new TournamentRegistrationDateException("Registration limit date too soon");
            }
            _tournamentRepository.AddWithCategories(t);
        }
        public void Delete(int id)
        {
            Tournament? tournament = _tournamentRepository.GetOneById(id);
            if (tournament == null)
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
            if (userId is null)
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
            if (t.Status != DL.Enums.StatusEnum.WaitingPlayers)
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
            if (t.WomenOnly && u.Gender != DL.Enums.Gender.Female)
            {
                throw new TournamentGenderException("This tournament is reserved for women.");
            }
            if ((t.MinElo is not null && u.Elo < t.MinElo) || (t.MaxElo is not null && u.Elo > t.MaxElo))
            {
                throw new TournamentEloException("Your ELO is not in the range !");
            }

            if (_tournamentRepository.IsUserRegistered(tournamentId, u.Id))
            {
                throw new TournamentAlreadyRegisteredException("You are already registered for this tournament.");
            }


            _tournamentRepository.RegisterUser(tournamentId, u.Id);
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
            if (t.Status != DL.Enums.StatusEnum.WaitingPlayers)
            {
                throw new TournamentStatusException($"This tournament status is {t.Status.ToString()}, which does not allow to unregister.");
            }

            _tournamentRepository.UnregisterUser((int)userId, tournamentId);
            t.RegisteredNumber--;
            _tournamentRepository.Update(t);
        }
        public void Start(int tournamentId)
        {
            Tournament t = _tournamentRepository.GetOneById(tournamentId);
            if (t is null)
            {
                throw new NullTournamentException("Tournament does not exist.");
            }
            if (t.RegisteredNumber % 2 != 0 || t.RegisteredNumber < t.MinPlayers || t.RegisteredNumber > t.MaxPlayers)
            {
                throw new TournamentPlayersNumberExeption("Invalid number of players");
            }
            _tournamentRepository.AddTournamentRounds(GenerateTournament(t.Id));
            t.CurrentRound = 1;
            t.Status = DL.Enums.StatusEnum.Running;
            _tournamentRepository.Update(t);
        }
        public void NextRound(int tournamentId)
        {
            Tournament t = _tournamentRepository.GetOneById(tournamentId);
            List<TournamentEncounter> tr = _tournamentRepository.GetOneRoundEncounters(tournamentId, t.CurrentRound);
            if (tr.Where(r => r.Winner == null).ToList().Count() > 0)
            {
                throw new TournamentUnfinishedRoundException("Round is not over, one or more encounter(s) have not been played.");
            }
            if(t.CurrentRound + 1 > (t.RegisteredNumber - 1) * 2)
            {
                throw new TournamentLastRoundException("This is the last round.");
            }

            t.CurrentRound++;
            _tournamentRepository.Update(t);
        }
        public void EditEncounterResult(int encounterId, byte? winner)
        {
            _tournamentRepository.EditEncounterResult(encounterId, winner); 
        }
        public List<TournamentEncounter> GetEncounters(int tournamentId, int? currentRound = null)
        {
            return _tournamentRepository.GetTournamentEncounters(tournamentId, currentRound);
        }
        public List<TournamentEncounter> GetOneRoundEncounters(int tournamentId, int round)
        {
            return _tournamentRepository.GetOneRoundEncounters(tournamentId,round);
        }

        public List<User> GetTournamentUsers(int tournamentId)
        {
            return _tournamentRepository.GetTournamentUsers(tournamentId);  
        }

        private List<TournamentEncounter> GenerateTournament(int tournamentId)
        {
            List<User> players = _tournamentRepository.GetTournamentUsers(tournamentId);
            List<TournamentEncounter> rounds = [];

            Console.WriteLine("Tournoi Round-Robin Aller-Retour\n");

            int totalRounds = (players.Count - 1) * 2;
            
            int halfRound = players.Count - 1;

            for (int r = 0; r < totalRounds; r++)
            {

                for (int i = 0; i < players.Count / 2; i++)
                {
                    int index1, index2;

                    if (r < halfRound) 
                    {
                        index1 = (r + i) % (players.Count - 1);
                        index2 = (players.Count - 1 - i + r) % (players.Count - 1);
                    }
                    else
                    {
                        index2 = (r - halfRound + i) % (players.Count - 1);
                        index1 = (players.Count - 1 - i + (r - halfRound)) % (players.Count - 1);
                    }

                    if (i == 0)
                    {
                        index2 = players.Count - 1;
                    }

                    User p1 = players[index1];
                    User p2 = players[index2];

                    rounds.Add(new TournamentEncounter()
                    {
                        Tournament_Id = tournamentId,
                        User1Id = p1.Id,
                        User2Id = p2.Id,
                        Round = r + 1,
                    });
                }
            }
            return rounds.OrderBy(r => r.Round).ToList();            
        }


    }
}
