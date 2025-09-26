using System.ComponentModel.DataAnnotations;

namespace WellnessApi.Dtos
{
    public class ChallengeModel
    {
        public Guid ChallengeId { get; set; }
        public string Name { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Goal { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } 
        public Guid CreatorID { get; set; }
    }
}
