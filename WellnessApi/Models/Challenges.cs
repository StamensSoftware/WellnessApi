using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WellnessApi.Dtos;

namespace WellnessApi.Models
{
    public class Challenges
    {
        [Key]
        public Guid ChallengeId { get; set; }
        [Required]
        public string Name { get; set; } 
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }
        [Required]
        public string Goal { get; set; } = string.Empty; 

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public Guid CreatorID { get; set; }

        [ForeignKey(nameof(CreatorID))]
        public User? Creator { get; set; }
    }
}
