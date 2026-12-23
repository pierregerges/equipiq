using EquipIQ.Core.Common.Interfaces;

using Microsoft.Extensions.DependencyInjection;

namespace EquipIQ.Application.Common.DomainEvents;

/// <summary>
/// What it does: for each event, it asks the DI container for every 
/// handler registered for that exact event type, 
/// then calls each one. 
/// Reflection is needed here because the event's type is only known at runtime. Registered in DependencyInjection
/// </summary>
/// <param name="serviceProvider"></param>
internal sealed class DomainEventDispatcher(IServiceProvider serviceProvider) : IDomainEventDispatcher
{
    public async Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken)
    {
        foreach (var domainEvent in domainEvents)
        {
            // For a WorkOrderCreated event this builds IDomainEventHandler<WorkOrderCreated>.
            var handlerType = typeof(IDomainEventListener<>).MakeGenericType(domainEvent.GetType());
            var handleMethod = handlerType.GetMethod(nameof(IDomainEventListener<IDomainEvent>.Handle))!;

            foreach (var handler in serviceProvider.GetServices(handlerType))
            {
                var task = (Task)handleMethod.Invoke(handler, [domainEvent, cancellationToken])!;
                await task;
            }
        }
    }
}