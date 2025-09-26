using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using WellnessApi.Models;

namespace WellnessApi.Dtos
{
    public class User : IdentityUser<Guid>
    {

        public ICollection<Challenges> Challenges { get; set; } = new List<Challenges>();

        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }

        public ICollection<LeaderboardEntry> LeaderboardEntries { get; set; } = new List<LeaderboardEntry>();

    }

}
