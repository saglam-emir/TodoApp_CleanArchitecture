
using TodoApp.Domain.Enums;

namespace TodoApp.Application.DTOs.User
{
    public class UserDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; } 
        
        public string? Password { get; set; } // ıdentity user passwordhash

        public UserRoles? Role { get; set; }  

        // maybe add email and role later

    }
}
