using CondERP.Data.Models;
using CondERP.Domains.Notifications.Dtos;

namespace CondERP.Domains.Notifications.Mappers
{
  public class NotificationMapper
  {
    public static NotificationGetDto MapNotificationModelToGetDto(UserNotificationModel userNotificationModel)
    {
      return new()
      {
        PublicId = userNotificationModel.Notification.PublicId,
        Name = userNotificationModel.Notification.Name,
        SendDate = userNotificationModel.Notification.SendDate,
        EntityType = userNotificationModel.Notification.EntityType,
        EntityPublicId = userNotificationModel.Notification.EntityPublicId,
        Title = userNotificationModel.Notification.Title,
        Message = userNotificationModel.Notification.Message,
        Seen = userNotificationModel.Seen
      };
    }
  }
}
