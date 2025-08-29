using System.ComponentModel.DataAnnotations;
using TodoApp.Domain.Enums;

namespace TodoApp.Application.DTOs.User
{
    public class RegisterRequestDto
    {
        [Required]
        public string? FirstName { get; set; }
        [Required]
        public string? LastName { get; set; }
        [Required]
        public string? Email { get; set; }
        [Required]
        public string? Password { get; set; } // ıdentity user passwordhash
        [Required]
        public UserRoles? Role { get; set; }
    }
}
