using System.ComponentModel.DataAnnotations;

namespace TournoiEchecs.Models.Users
{
    public class LoginFormDto
    {
        [Required]
        public string Login { get; set; } = null!;
        [Required]
        public string Password { get; set; } = null!;
    }
}