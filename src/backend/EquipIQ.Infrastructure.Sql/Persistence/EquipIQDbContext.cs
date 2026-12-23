using EquipIQ.Core.Common;
using EquipIQ.Core.Common.Interfaces;
using EquipIQ.Core.WorkOrders;

using Microsoft.EntityFrameworkCore;

namespace EquipIQ.Infrastructure.Sql.Persistence;

/// <summary>
/// EF Core's door to the database. Each DbSet is one table.
/// It also acts as the Unit of Work: SaveChangesAsync writes all pending changes together.
/// </summary>
public sealed class EquipIQDbContext(DbContextOptions<EquipIQDbContext> options)
    : DbContext(options), IUnitOfWork
{
    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Finds every table-setup class in this project (like WorkOrderConfiguration).
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EquipIQDbContext).Assembly);
    }
}