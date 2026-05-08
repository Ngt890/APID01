using Microsoft.AspNetCore.Identity;

namespace APID01.Model
{
    public class ApplicationUser: IdentityUser
    {
        public string? Address { get; set; }
    }
}
