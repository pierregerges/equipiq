using EquipIQ.Core.Common;
using EquipIQ.Core.WorkOrders;
using EquipIQ.Infrastructure.Sql.Persistence;

using Microsoft.EntityFrameworkCore;

namespace EquipIQ.Infrastructure.Sql.Persistence.Repositories;

public sealed class WorkOrderRepository(EquipIQDbContext dbContext) : IWorkOrderRepository
{
    public Task<WorkOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return dbContext.WorkOrders.FirstOrDefaultAsync(workOrder => workOrder.Id == id, cancellationToken);
    }

    public async Task<PagedResult<WorkOrder>> SearchAsync(WorkOrderSearchCriteria criteria, CancellationToken cancellationToken)
    {
        // Read-only: no change tracking needed, which makes it faster.
        var query = dbContext.WorkOrders.AsNoTracking();

        // Each filter is added only when the caller asked for it.
        if (criteria.Status is { } status)
        {
            query = query.Where(workOrder => workOrder.Status == status);
        }

        if (criteria.Priority is { } priority)
        {
            query = query.Where(workOrder => workOrder.Priority == priority);
        }

        if (!string.IsNullOrWhiteSpace(criteria.SearchText))
        {
            var text = criteria.SearchText.Trim();
            query = query.Where(workOrder =>
                workOrder.Title.Contains(text) ||
                workOrder.Description.Contains(text) ||
                workOrder.EquipmentName.Contains(text));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(workOrder => workOrder.CreatedAt)
            .ThenBy(workOrder => workOrder.Id) // a stable order, so pages never overlap
            .Skip((criteria.Page - 1) * criteria.PageSize)
            .Take(criteria.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<WorkOrder>(items, criteria.Page, criteria.PageSize, totalCount);
    }

    public async Task AddAsync(WorkOrder workOrder, CancellationToken cancellationToken)
    {
        await dbContext.WorkOrders.AddAsync(workOrder, cancellationToken);
    }

    public void Remove(WorkOrder workOrder)
    {
        dbContext.WorkOrders.Remove(workOrder);
    }
}