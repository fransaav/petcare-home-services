using System.Threading.Tasks;

namespace PetCare.Core.Interfaces;

public interface INotificationService
{
    /// <summary>
    /// Sends a notification (email/sms) to a specific recipient.
    /// </summary>
    Task SendNotificationAsync(string to, string subject, string body);
}
