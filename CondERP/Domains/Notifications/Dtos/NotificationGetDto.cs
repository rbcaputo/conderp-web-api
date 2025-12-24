using CondERP.Resources.Types;

namespace CondERP.Domains.Notifications.Dtos
{
  public class NotificationGetDto
  {
    public string PublicId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public DateOnly SendDate { get; set; }

    public EntityType EntityType { get; set; }

    public string EntityPublicId { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string? Message { get; set; }

    public bool Seen { get; set; }
  }
}
