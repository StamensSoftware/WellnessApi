using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WellnessApi.Dtos;

namespace WellnessApi.Models
{
    public class LeaderboardEntry
    {
        [Key]
        public Guid Id { get; set; } 
        public Guid ParticipantId { get; set; }
        public decimal TotalProgress { get; set; }

        [ForeignKey(nameof(ParticipantId))]
        public User? User { get; set; }
    }
}
