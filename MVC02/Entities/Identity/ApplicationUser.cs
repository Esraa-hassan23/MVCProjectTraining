using Microsoft.AspNetCore.Identity;

namespace MVC02.Entities.Identity
{
    public class ApplicationUser :IdentityUser
    {
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
    }
}
