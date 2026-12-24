using EquipIQ.Core.WorkOrders.Enums;

namespace EquipIQ.Api.ViewModels;

/// <summary>What a client sends to move a work order to a new status.</summary>
public sealed record ChangeWorkOrderStatusViewModel(WorkOrderStatus Status);