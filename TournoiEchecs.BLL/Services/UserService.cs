using Isopoh.Cryptography.Argon2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TournoiEchecs.BLL.Exceptions.Tournament;
using TournoiEchecs.DAL.Reopsitories;
using TournoiEchecs.DL.Entities;

namespace TournoiEchecs.BLL.Services
{
    public class UserService
    {
        private UserRepository _userRepository;
        public UserService(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public List<User> GetAllUsers()
        {
            return _userRepository.GetAll();
        }

        public void Register(User u)
        {
            if(_userRepository.ExistByPseudo(u.Pseudo) || _userRepository.ExistByEmail(u.Email))
            {
                throw new Exception("User already exist !");
            }

            if(u.Elo == null)
            {
                u.Elo = 1200;
            }
            else if(u.Elo < 0 || u.Elo > 3000)
            {
                throw new Exception("Error: Elo between 0 & 3000");
            }

            u.Password = Argon2.Hash(u.Password);
            _userRepository.Add(u);
        }
        public User Login(string login, string password)
        {
            User? u = _userRepository.GetByLogin(login);
            if(u == null)
            {
                throw new Exception("User doesn't exist");
            }

            if (!Argon2.Verify(u.Password, password))
            {
                throw new Exception("Incorrect password");
            }
            return u;
        }
    }
}