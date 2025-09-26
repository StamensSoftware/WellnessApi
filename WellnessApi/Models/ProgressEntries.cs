using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WellnessApi.Dtos;

namespace WellnessApi.Models
{
    public class ProgressEntries
    {
        [Key]
        public Guid ProgressId { get; set; }

        [Required]
        public Guid ChallengeId { get; set; }

        [ForeignKey(nameof(ChallengeId))]
        public Challenges Challenge { get; set; }

        [Required]
        public Guid ParticipantId { get; set; }

        [ForeignKey(nameof(ParticipantId))]
        public User Participant { get; set; }

        [Required]
        public string ProgressValue { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }
    }
}
