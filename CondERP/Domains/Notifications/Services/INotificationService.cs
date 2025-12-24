using CondERP.Domains.Notifications.Dtos;
using CondERP.Domains.Notifications.Models;

namespace CondERP.Domains.Notifications.Services
{
  public interface INotificationService
  {
    public Task CreateAndBroadcastNotificationAsync(NotificationModel notificationModel, CancellationToken cancellationToken);
    public Task<bool> ToggleUserNotificationSeenByPublicIdAsync(string userPublicId, string notificationPublicId, CancellationToken cancellationToken);
    public Task<int> GetUnseenNotificationsCountByPublicIdAsync(string userPublicId, CancellationToken cancellationToken);
    public Task<List<NotificationGetDto>> GetAllUserNotificationsByPublicIdAsync(string userPublicId, CancellationToken cancellationToken);
  }
}
