
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using RabbitMQ.Client;
using WellnessApi.Data;
using WellnessApi.Dtos;
using WellnessApi.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using WellnessApi.Interface;
using Microsoft.AspNetCore.Mvc;

// Presentation Layer
namespace WellnessApi.Controllers
{
    [ApiController]
    [Route("api")]

    public class ChallengesController : ControllerBase
    {
        private readonly IChallengeService _challengeService;
        private readonly ILogger<ChallengesController> _logger;

        public ChallengesController(IChallengeService challengeService, ILogger<ChallengesController> logger)
        {
            _challengeService = challengeService;
            _logger = logger;
        }

        [Authorize]
        [HttpPost("challenges")]
        public async Task<IActionResult> CreateChallenge([FromBody] CreateChallengeDto dto)
        {
            var username = HttpContext.User.Identity?.Name;

            if (username == null)
                return Unauthorized();
            var challenge = await _challengeService.CreateChallengeAsync(dto, username);

             return Created($"/api/challenges/{challenge.ChallengeId}", challenge);
        }
        [Authorize]
        [HttpPost("{challengeId}/progress")]
        public async Task<IActionResult> SubmitProgress(Guid challengeId, [FromBody] SubmitProgressDto dto)
        {
            var username = User.Identity?.Name; 
            if (string.IsNullOrEmpty(username))
                return Unauthorized();

            await _challengeService.SubmitProgressAsync(challengeId, dto , username);
            return Ok(new { success = true, message = "Progress submitted" });
        }

        [Authorize]
        [HttpGet("{challengeId}/leaderboard")]
        public async Task<IActionResult> GetLeaderboard(Guid challengeId)
        {
            var leaderboard = await _challengeService.GetLeaderboardAsync(challengeId);
            return Ok(leaderboard);
        }

        [Authorize]
        [HttpGet("{userId}/active")]
        public async Task<IActionResult> GetActiveChallenges(string userId)
        {
            var challenges = await _challengeService.GetActiveChallengesAsync(userId);
            return Ok(challenges);
        }
    }
}