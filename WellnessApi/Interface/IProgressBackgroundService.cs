namespace WellnessApi.Interface
{
    public interface IProgressBackgroundService
        
    {
        Task ExecuteAsync(CancellationToken stoppingToken);
    }
}
