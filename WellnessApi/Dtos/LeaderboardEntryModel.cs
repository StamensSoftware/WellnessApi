namespace WellnessApi.Dtos
{
    public class LeaderboardEntryModel
    {
        public Guid ParticipantId { get; set; }
        public decimal TotalProgress { get; set; }
    }
}
