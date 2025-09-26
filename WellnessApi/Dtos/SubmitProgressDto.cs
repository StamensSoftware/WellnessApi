namespace WellnessApi.Dtos
{
    public class SubmitProgressDto
    {
        public string ChallengeId { get; set; }
        public string ParticipantId { get; set; } 
        public string ProgressValue { get; set; }
        public DateTime Timestamp { get; set; }

    }
}
