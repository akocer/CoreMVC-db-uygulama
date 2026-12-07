using Microsoft.AspNetCore.Identity;

namespace uy01.Models
{
    public class AppUser:IdentityUser
    {
        public string FullName { get; set; }
        public string PhotoUrl { get; set; }
    }
}
