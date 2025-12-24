namespace CondERP.Events.Services
{
  // Handler for domain event type.
  public interface IDomainEventHandler<TEvent> where TEvent : IDomainEvent
  {
    public Task HandleEventAsync(TEvent @event, CancellationToken cancellationToken);
  }
}
