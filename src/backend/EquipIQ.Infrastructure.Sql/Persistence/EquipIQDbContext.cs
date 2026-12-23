using EquipIQ.Application.Common.DomainEvents;
using EquipIQ.Core.Common;
using EquipIQ.Core.Common.Interfaces;
using EquipIQ.Core.WorkOrders;

using Microsoft.EntityFrameworkCore;

namespace EquipIQ.Infrastructure.Sql.Persistence;

/// <summary>
/// EF Core's door to the database. Each DbSet is one table.
/// It also acts as the Unit of Work: SaveChangesAsync writes all pending changes together.
/// and only after that succeeds does it publish the domain events.
/// </summary>
public sealed class EquipIQDbContext(DbContextOptions<EquipIQDbContext> options, IDomainEventDispatcher domainEventDispatcher)
    : DbContext(options), IUnitOfWork
{
    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Finds every table-setup class in this project (like WorkOrderConfiguration).
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EquipIQDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // 1. Remember which entities raised events (and what the events are) before saving.
        var entitiesWithEvents = ChangeTracker.Entries<Entity>()
            .Select(entry => entry.Entity)
            .Where(entity => entity.DomainEvents.Count > 0)
            .ToList();

        var domainEvents = entitiesWithEvents
            .SelectMany(entity => entity.DomainEvents)
            .ToList();

        // 2. Save. If this throws, the code below never runs, so no event is published.
        var rowsChanged = await base.SaveChangesAsync(cancellationToken);

        // 3. Clear the events first, so a handler that saves again cannot publish them twice.
        foreach (var entity in entitiesWithEvents)
        {
            entity.ClearDomainEvents();
        }

        // 4. The data is safely stored, so now it is true to announce what happened.
        await domainEventDispatcher.DispatchAsync(domainEvents, cancellationToken);

        return rowsChanged;
    }
}