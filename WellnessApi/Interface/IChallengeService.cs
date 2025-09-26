using WellnessApi.Dtos;

namespace WellnessApi.Interface
{
    public interface IChallengeService
    {
        Task<ChallengeModel> CreateChallengeAsync(CreateChallengeDto dto, string username);
        Task<bool> SubmitProgressAsync(Guid challengeId, SubmitProgressDto dto , string username);
        Task<List<LeaderboardEntryModel>> GetLeaderboardAsync(Guid challengeId);
        Task<List<ChallengeModel>> GetActiveChallengesAsync(string userId);
    }
}
