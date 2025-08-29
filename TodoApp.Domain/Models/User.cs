using Microsoft.AspNetCore.Identity;
using TodoApp.Domain.Enums;

namespace TodoApp.Domain.Models
{
    public class User : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public UserRoles Role { get; set; } = UserRoles.Standart; // default normal user


        public User(string firstName, string lastName, UserRoles role) : base()
        {
            FirstName = firstName;
            LastName = lastName;
            Role = role;
        }
    }
}
