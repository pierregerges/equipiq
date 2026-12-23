using EquipIQ.Application.Common.DomainEvents;
using EquipIQ.Core.Common.Interfaces;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EquipIQ.Infrastructure.Sql.Persistence;

public sealed class EquipIQDbContextFactory : IDesignTimeDbContextFactory<EquipIQDbContext>
{
    public EquipIQDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<EquipIQDbContext>()
            .UseSqlServer("Server=localhost;Database=EquipIQ_DesignTime;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        return new EquipIQDbContext(options, new NoDomainEventDispatcher());
    }

    // The migration tools never save data, so there is nothing to announce.
    private sealed class NoDomainEventDispatcher : IDomainEventDispatcher
    {
        public Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken)
            => Task.CompletedTask;
    }
}