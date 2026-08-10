using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using PetCare.Core.Interfaces;

namespace PetCare.Infrastructure.Services;

public class DummyNotificationService : INotificationService
{
    private readonly ILogger<DummyNotificationService> _logger;

    public DummyNotificationService(ILogger<DummyNotificationService> logger)
    {
        _logger = logger;
    }

    public Task SendNotificationAsync(string to, string subject, string body)
    {
        // For the Session 2 Monolith, we simulate sending the email by logging to the console.
        _logger.LogInformation("==========================================");
        _logger.LogInformation($"[NOTIFICATION] To: {to}");
        _logger.LogInformation($"[SUBJECT] {subject}");
        _logger.LogInformation($"[BODY] {body}");
        _logger.LogInformation("==========================================");

        return Task.CompletedTask;
    }
}
