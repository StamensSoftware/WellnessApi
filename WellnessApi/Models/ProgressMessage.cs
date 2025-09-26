namespace WellnessApi.Models
{
    public class ProgressMessage
    {
        public Guid ChallengeId { get; set; }
        public Guid ParticipantId { get; set; }
        public string ProgressValue { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
