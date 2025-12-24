using CondERP.Resources.Types;

namespace CondERP.Events
{
  public record DomainEvent(
    string Name,
    UserType[] ReceiverTypes,
    DateOnly SendDate,
    EntityType EntityType,
    string EntityPublicId,
    string Title,
    string? Message = null
  ) : IDomainEvent;
}
