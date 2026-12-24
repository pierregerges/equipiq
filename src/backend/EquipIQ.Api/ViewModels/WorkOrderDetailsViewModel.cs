using EquipIQ.Core.WorkOrders.Enums;

namespace EquipIQ.Api.ViewModels;

/// <summary>What a client sends to create or update a work order.</summary>
public sealed record WorkOrderDetailsViewModel(
    string Title,
    string Description,
    string EquipmentName,
    WorkOrderPriority Priority);