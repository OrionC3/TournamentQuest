using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using TournoiEchecs.DL.Enums;

namespace TournoiEchecs.Models.Users
{
    public class UserIndexDto
    {
        public string Pseudo { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime BirthDate { get; set; }
        public Gender Gender { get; set; }
        public int Elo { get; set; }
    }
}
