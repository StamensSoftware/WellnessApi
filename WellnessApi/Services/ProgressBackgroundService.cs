
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using WellnessApi.Data;
using WellnessApi.Models;


namespace WellnessApi.Services
{
    public class ProgressBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IDistributedCache _cache;
        private readonly IConnection _rabbitConnection;
        private readonly ConcurrentDictionary<(Guid, Guid), Task> _inFlightUpdates = new();

        public ProgressBackgroundService(IServiceScopeFactory scopeFactory, IDistributedCache cache, IConnection rabbitConnection)
        {
            _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
            _cache = cache;
            _rabbitConnection = rabbitConnection;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var channel = _rabbitConnection.CreateModel();
            channel.QueueDeclare(queue: "progress_queue", durable: true, exclusive: false, autoDelete: false, arguments: null);
            channel.BasicQos(prefetchSize: 0, prefetchCount: 1, global: false);

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.Received += async (model, ea) =>
            {
                var body = ea.Body.ToArray();
                ProgressMessage message;

                try
                {
                    message = JsonSerializer.Deserialize<ProgressMessage>(Encoding.UTF8.GetString(body));
                }
                catch
                {
                    channel.BasicAck(ea.DeliveryTag, multiple: false);
                    return;
                }

                if (message == null || !decimal.TryParse(message.ProgressValue, out _) || message.ChallengeId == Guid.Empty)
                {
                    channel.BasicAck(ea.DeliveryTag, multiple: false);
                    return;
                }

                var key = (message.ChallengeId, message.ParticipantId);
                var tcs = new TaskCompletionSource<bool>();

                
                Task updateTask = null;

              
                updateTask = _inFlightUpdates.AddOrUpdate(
                    key,
                   
                    tcs.Task,
                   
                    (k, oldTask) => oldTask.ContinueWith(_ => tcs.Task, stoppingToken).Unwrap() 
                );

                await updateTask;

                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var context = scope.ServiceProvider.GetRequiredService<WellnessDbContext>();
                    var cache = scope.ServiceProvider.GetRequiredService<IDistributedCache>();

                   
                    var progressEntry = new ProgressEntries
                    {
                        ProgressId = Guid.NewGuid(),
                        ChallengeId = message.ChallengeId,
                        ParticipantId = message.ParticipantId,
                        ProgressValue = message.ProgressValue,
                        CreatedDate = message.Timestamp
                    };

                    await context.ProgressEntries.AddAsync(progressEntry, stoppingToken);

                  
                    await context.SaveChangesAsync(stoppingToken);

                   
                    await UpdateLeaderboardCache(cache, context, message.ChallengeId, stoppingToken);

                  
                    channel.BasicAck(ea.DeliveryTag, multiple: false);
                }
                catch (Exception ex)
                {
                  
                    channel.BasicReject(ea.DeliveryTag, true);
                }
                finally
                {
                    
                    tcs.TrySetResult(true);

                   
                    _inFlightUpdates.TryRemove(key, out _);
                }
            };

            channel.BasicConsume(queue: "progress_queue", autoAck: false, consumer: consumer);
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }

        private async Task UpdateLeaderboardCache(IDistributedCache cache, WellnessDbContext context, Guid challengeId, CancellationToken stoppingToken)
        {
            var cacheKey = $"leaderboard:{challengeId}";

           
            var leaderboardFromDb = await context.ProgressEntries
                .Where(p => p.ChallengeId == challengeId)
                .GroupBy(p => p.ParticipantId)
                .Select(g => new LeaderboardEntry
                {
                    ParticipantId = g.Key,
                    TotalProgress = g.Sum(p => Convert.ToDecimal(p.ProgressValue))
                })
                .OrderByDescending(x => x.TotalProgress)
                .Take(10)
                .ToListAsync(stoppingToken);

            var serializedLeaderboard = JsonSerializer.Serialize(leaderboardFromDb);
            await cache.SetStringAsync(cacheKey, serializedLeaderboard, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            }, stoppingToken);
        }
    }
}
