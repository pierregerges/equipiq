using EquipIQ.Application.Common.DomainEvents;
using EquipIQ.Core.WorkOrders;

using Microsoft.Extensions.Logging;

namespace EquipIQ.Application.WorkOrders.CreateWorkOrder;

/// <summary>Reacts to a new work order, after it has been saved.</summary>
public sealed class WorkOrderCreatedHandler(ILogger<WorkOrderCreatedHandler> logger)
    : IDomainEventListener<WorkOrderCreated>
{
    public Task Handle(WorkOrderCreated domainEvent, CancellationToken cancellationToken)
    {
        logger.LogInformation("Work order created and saved: {WorkOrderCreated}", domainEvent);
        return Task.CompletedTask;
    }
}