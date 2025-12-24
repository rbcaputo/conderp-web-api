using CondERP.Domains.Notifications.Services;

namespace CondERP.Events.Services
{
  // Handles any <DomainEvent> by calling through to NotificationService.
  public class DomainEventHandler(INotificationService notificationService) : IDomainEventHandler<DomainEvent>
  {
    public Task HandleEventAsync(DomainEvent domainEvent, CancellationToken cancellationToken)
    {
      return notificationService.CreateAndBroadcastNotificationAsync(new()
      {
        Name = domainEvent.Name,
        ReceiverTypes = domainEvent.ReceiverTypes,
        SendDate = domainEvent.SendDate,
        EntityType = domainEvent.EntityType,
        EntityPublicId = domainEvent.EntityPublicId,
        Title = domainEvent.Title,
        Message = domainEvent.Message
      }, cancellationToken);
    }
  }
}
