using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BackgroundServices;

public sealed class ExpiredAdsBackgroundService : BackgroundService
{
    private static readonly TimeSpan CheckInterval = TimeSpan.FromMinutes(5);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ExpiredAdsBackgroundService> _logger;

    public ExpiredAdsBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<ExpiredAdsBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Expired ads background service started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(CheckInterval, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }

            try
            {
                await DeactivateExpiredAdsAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "An error occurred while checking expired ads.");
            }
        }
    }

    private async Task DeactivateExpiredAdsAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Checking for expired ads.");

        var now = DateTime.UtcNow;

        await using var scope = _scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var expiredAds = await dbContext.Ads
            .Where(ad => ad.Status == "Active" && ad.ExpiresAt <= now)
            .ToListAsync(cancellationToken);

        _logger.LogInformation("Found {ExpiredAdCount} expired ads.", expiredAds.Count);

        if (expiredAds.Count == 0)
        {
            _logger.LogInformation("No expired ads found.");
            return;
        }

        foreach (var ad in expiredAds)
        {
            ad.Status = "Inactive";
            ad.UpdatedAt = now;
        }

        var changedCount = await dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Deactivated {ChangedAdCount} expired ads.", changedCount);
    }
}
