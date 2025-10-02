using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using TournoiEchecs.DL.Enums;

namespace TournoiEchecs.Models.Users
{
    public class RegisterFormDto
    {
        [Required]
        [MaxLength(50)]
        public string Pseudo { get; set; }
        [Required]
        [MaxLength(200)]
        public string Email { get; set; }
        [Required]
        [MaxLength(255)]
        public string Password { get; set; }
        [Required]
        [DisplayName("Birth Date")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }
        [Required]
        [MaxLength(50)]
        public Gender Gender { get; set; }
        public int Elo { get; set; }
    }
}