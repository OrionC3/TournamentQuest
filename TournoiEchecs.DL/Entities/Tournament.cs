using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TournoiEchecs.DL.Enums;

namespace TournoiEchecs.DL.Entities
{
    public class Tournament
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public int RegisteredNumber { get; set; }
        public int MinPlayers { get; set; }
        public int MaxPlayers { get; set; }
        public int MinElo { get; set; }
        public int MaxElo { get; set; }
        public StatusEnum Status { get; set; }
        public int CurrentRound { get; set; }
        public bool WomenOnly { get; set; }
        public DateTime RegistrationEndDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdateDate { get; set; }
    }
}