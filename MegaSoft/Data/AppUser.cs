using Microsoft.AspNetCore.Identity;

namespace MegaSoft.Data
{
    public class AppUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? ProfilePicture { get; set; }
    }
}
