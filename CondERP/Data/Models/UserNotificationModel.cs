using CondERP.Domains.Notifications.Models;
using CondERP.Domains.Personnel.Users.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CondERP.Data.Models
{
  [Table("UserNotification")]
  public class UserNotificationModel
  {
    [Key]
    public int Id { get; private set; }

    public int NotificationId { get; set; }

    public NotificationModel Notification { get; set; } = new();

    public int? UserId { get; set; }

    public UserModel? User { get; set; } = new();

    public bool Seen { get; set; } = false;
  }
}
