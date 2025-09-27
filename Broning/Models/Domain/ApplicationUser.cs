using Microsoft.AspNetCore.Identity;

namespace Broning.Models.Domain
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;

        public string Gender { get; set; } = string.Empty;  

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
