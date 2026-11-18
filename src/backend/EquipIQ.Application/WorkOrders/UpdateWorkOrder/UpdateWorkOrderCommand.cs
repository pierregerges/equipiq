using EquipIQ.Core.WorkOrders.Enums;

using Mediator;

namespace EquipIQ.Application.WorkOrders.UpdateWorkOrder;

public sealed record UpdateWorkOrderCommand(
    Guid Id,
    string Title,
    string Description,
    string EquipmentName,
    WorkOrderPriority Priority) : ICommand<WorkOrderDto>;