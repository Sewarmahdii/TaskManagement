using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Dtos.Auth
{
    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;
    }
}

