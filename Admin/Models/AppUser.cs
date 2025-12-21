using Microsoft.AspNetCore.Identity;

namespace Admin.Models
{
    public class AppUser : IdentityUser
    {
        public string Name { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        public string Apk { get; set; } = string.Empty;
    }
}
