using Microsoft.AspNetCore.Identity;

namespace Controller.Data
{
    // Application user with a couple of extra profile fields.
    public class User : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}