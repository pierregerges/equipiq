using EquipIQ.Core.Common.Enums;

using Mediator;

namespace EquipIQ.Application.WorkOrders.ChangeWorkOrderStatus;

public sealed record ChangeWorkOrderStatusCommand(Guid Id, WorkOrderStatus Status)
    : ICommand<WorkOrderDto>;