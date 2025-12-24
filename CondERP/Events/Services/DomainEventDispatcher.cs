namespace CondERP.Events.Services
{
  public class DomainEventDispatcher(IServiceProvider serviceProvider) : IDomainEventDispatcher
  {
    public async Task DispatchEventAsync<TEvent>(TEvent @event, CancellationToken cancellationToken) where TEvent : IDomainEvent
    {
      IEnumerable<IDomainEventHandler<TEvent>> handlers = serviceProvider.GetServices<IDomainEventHandler<TEvent>>();

      foreach (IDomainEventHandler<TEvent> handler in handlers)
        await handler.HandleEventAsync(@event, cancellationToken);
    }
  }
}
