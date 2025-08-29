

using System.ComponentModel.DataAnnotations;

namespace TodoApp.Application.DTOs.User
{
    public class LoginRequestDto
    {
        [Required]
        public string? Email { get; set; }

        [Required]
        public string? Password { get; set; }
    }
}
