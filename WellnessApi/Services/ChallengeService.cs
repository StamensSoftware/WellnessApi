using Microsoft.Extensions.Caching.Distributed;
using RabbitMQ.Client;
using System.Text.Json;
using System.Text;
using WellnessApi.Data;
using WellnessApi.Dtos;
using WellnessApi.Models;
using Microsoft.EntityFrameworkCore;
using WellnessApi.Interface;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace WellnessApi.Services
{
    public class ChallengeService: IChallengeService
    {
        private readonly UserManager<User> _userManager;
        private readonly WellnessDbContext _context;
        private readonly IConnection _rabbitConnection;
        private readonly IDistributedCache _cache;

        public ChallengeService(WellnessDbContext context, IConnection rabbitConnection, IDistributedCache cache,  UserManager<User> userManager)
        {
            _context = context;
            _rabbitConnection = rabbitConnection;
            _cache = cache;
            _userManager = userManager;
        }

        public async Task<ChallengeModel> CreateChallengeAsync(CreateChallengeDto dto, string username)
        {
            var userData = await _userManager.FindByNameAsync(username);
            if (userData == null)
                throw new Exception("User not found.");
            var challenge = new Challenges
            {
                Name = dto.Name,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Goal = dto.Goal,
                CreatorID = userData.Id,
                CreatedDate = DateTime.UtcNow

            };

            _context.Challenges.Add(challenge);
            await _context.SaveChangesAsync();

            var result = new ChallengeModel()
            {
                Name = dto.Name,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Goal = dto.Goal,
                CreatorID = userData.Id,
                CreatedDate = DateTime.UtcNow,
                ChallengeId = challenge.ChallengeId
            };

            return result;
        }

        public async Task<bool> SubmitProgressAsync(Guid challengeId, SubmitProgressDto dto , string username)
        {
            if (!decimal.TryParse(dto.ProgressValue, out var parsedValue) || parsedValue < 0)
                throw new ArgumentException("Invalid progress value.");

            if (!Guid.TryParse(dto.ParticipantId, out var participantGuid))
                throw new ArgumentException("Invalid participantId.");

            if (!Guid.TryParse(dto.ChallengeId, out var dtoChallengeId) || dtoChallengeId != challengeId)
                throw new ArgumentException("ChallengeId mismatch.");

            if (!await _context.Challenges.AnyAsync(c => c.ChallengeId == challengeId))
                throw new KeyNotFoundException("Challenge not found.");

           
            var progressEntry = new ProgressEntries
            {
                ProgressId = Guid.NewGuid(),
                ChallengeId = challengeId,
                ParticipantId = participantGuid,
                ProgressValue = dto.ProgressValue,
                CreatedDate = dto.Timestamp
            };

            _context.ProgressEntries.Add(progressEntry);
            await _context.SaveChangesAsync();

            // Publish to RabbitMQ
            using var channel = _rabbitConnection.CreateModel();
            channel.QueueDeclare("progress_queue", durable: true, exclusive: false, autoDelete: false, arguments: null);

            var message = new
            {
                ChallengeId = dtoChallengeId,
                ParticipantId = participantGuid,
                ProgressValue = dto.ProgressValue,
                Timestamp = dto.Timestamp
            };

            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
            var properties = channel.CreateBasicProperties();
            properties.Persistent = true;

            channel.BasicPublish(exchange: "", routingKey: "progress_queue", basicProperties: properties, body: body);

            return true;
        }

        public async Task<List<LeaderboardEntryModel>> GetLeaderboardAsync(Guid challengeId)
        {
            var cacheKey = $"leaderboard:{challengeId}";
            var cached = await _cache.GetStringAsync(cacheKey);
            if (!string.IsNullOrEmpty(cached))
                return JsonSerializer.Deserialize<List<LeaderboardEntryModel>>(cached);

            var leaderboard = await _context.ProgressEntries
                .Where(p => p.ChallengeId == challengeId)
                .GroupBy(p => p.ParticipantId)
                .Select(g => new LeaderboardEntryModel
                {
                    ParticipantId = g.Key,
                    TotalProgress = g.Sum(p => Convert.ToDecimal(p.ProgressValue))
                })
                .OrderByDescending(x => x.TotalProgress)
                .Take(10)
                .ToListAsync();

            await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(leaderboard),
                new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) });

            return leaderboard;
        }

        public async Task<List<ChallengeModel>> GetActiveChallengesAsync(string userId)
        {
            var now = DateTime.UtcNow.Date;
            var result = await _context.Challenges
                 .Where(c => c.StartDate.Date <= now && c.EndDate.Date >= now)
                 .Select(x => new ChallengeModel()
                {
                    ChallengeId = x.ChallengeId,
                    StartDate = x.StartDate,
                    CreatorID = x.CreatorID,
                    EndDate = x.EndDate,
                    Goal = x.Goal,
                })
                .ToListAsync();

            return result;
        }
    }
}
