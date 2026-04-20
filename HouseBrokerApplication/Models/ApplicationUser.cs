using Microsoft.AspNetCore.Identity;

namespace HouseBrokerApplication.Models
{
    public enum UserRole
    {
        Seeker,
        Broker
    }

    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }

    }
}
