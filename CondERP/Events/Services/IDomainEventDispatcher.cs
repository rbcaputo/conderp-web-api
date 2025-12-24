namespace CondERP.Events.Services
{
  // Fires domain events to all registered handlers.
  public interface IDomainEventDispatcher
  {
    public Task DispatchEventAsync<TEvent>(TEvent @event, CancellationToken cancellationToken) where TEvent : IDomainEvent;
  }
}
