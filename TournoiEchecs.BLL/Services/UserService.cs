using Isopoh.Cryptography.Argon2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        public void Register(User u)
        {
            Console.WriteLine(u.Elo == 0);
            if(_userRepository.ExistByPseudo(u.Pseudo) || _userRepository.ExistByEmail(u.Email))
            {
                throw new Exception("User already exist !");
            }
            u.Password = Argon2.Hash(u.Password);
            _userRepository.Add(u);
        }
    }
}