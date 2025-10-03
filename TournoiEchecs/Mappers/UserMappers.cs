using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using TournoiEchecs.DL.Entities;
using TournoiEchecs.Models.Users;

namespace TournoiEchecs.Mappers
{
    public static class UserMappers
    {

        public static UserIndexDto ToUserIndexDto(this User u)
        {
            return new UserIndexDto()
            {
                Pseudo = u.Pseudo,
                Email = u.Email,
                BirthDate = u.BirthDate,
                Gender = u.Gender,
                Elo = u.Elo,
            };
        }
        public static User ToUser(this RegisterFormDto f)
        {
            return new User()
            {
                Pseudo = f.Pseudo,
                Email = f.Email,
                Password = f.Password,
                BirthDate = f.BirthDate,
                Gender = f.Gender,
                Elo = f.Elo,
            };
        }

        public static RegisterFormDto ToRegisterFormDto(this User u)
        {
            return new RegisterFormDto()
            {
                Pseudo = u.Pseudo,
                Email = u.Email,
                Password = u.Password,
                BirthDate = u.BirthDate,
                Gender = u.Gender,
                Elo = u.Elo,
            };
        }

        public static UserPlayerDto ToUserPlayerDto(this User u)
        {
            return new UserPlayerDto()
            {
                Id = u.Id,
                Pseudo = u.Pseudo,
            };
        }
    }
}
