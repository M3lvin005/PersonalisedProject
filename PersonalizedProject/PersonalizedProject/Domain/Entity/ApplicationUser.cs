using Microsoft.AspNetCore.Identity;

namespace PersonalizedProject.Domain.Entity
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Gender { get; set; } = "";
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public ICollection<ReadingList> ReadingLists { get; set; } = new List<ReadingList>();
    }
}
