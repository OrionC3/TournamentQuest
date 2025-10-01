using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TournoiEchecs.DL.Enums;

namespace TournoiEchecs.DL.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Pseudo { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime BirthDate { get; set; }
        public string Gender { get; set; }
        public int Elo { get; set; }
        public UserRole Role { get; set; }
    }
}