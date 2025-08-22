using System.Threading.Tasks;
using System.Collections.Generic;

namespace FixoraBackend.Interfaces
{
    public interface INotificationService
    {
        Task<List<Notification>> GetUserNotifications(System.Guid userId);
        Task SendNotification(System.Guid userId, string message);
        Task MarkAsRead(System.Guid notificationId);
        Task SendPayoutNotificationAsync(string userId, string status, decimal amount);
        Task SendAdminAlertAsync(string message);
    }
}
