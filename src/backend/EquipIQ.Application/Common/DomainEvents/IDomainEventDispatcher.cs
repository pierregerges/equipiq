using EquipIQ.Core.Common.Interfaces;

namespace EquipIQ.Application.Common.DomainEvents;

/// <summary>Finds and runs the handlers for a list of domain events.</summary>
public interface IDomainEventDispatcher
{
    Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken);
}