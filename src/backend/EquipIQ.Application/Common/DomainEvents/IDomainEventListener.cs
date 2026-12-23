using EquipIQ.Core.Common.Interfaces;

namespace EquipIQ.Application.Common.DomainEvents;

/// <summary>Reacts to one kind of domain event, after the data has been saved.</summary>
public interface IDomainEventListener<in TDomainEvent> where TDomainEvent : IDomainEvent
{
    Task Handle(TDomainEvent domainEvent, CancellationToken cancellationToken);
}