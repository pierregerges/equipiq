using EquipIQ.Core.Common.Interfaces;
using EquipIQ.Core.WorkOrders;
using EquipIQ.Infrastructure.Sql.Persistence;
using EquipIQ.Infrastructure.Sql.Persistence.Repositories;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EquipIQ.Infrastructure.Sql;

public static class DependencyInjection
{
    /// <summary>Registers everything the Infrastructure layer provides.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Aspire supplies this value when the app runs. It is never written in code.
        var connectionString = configuration.GetConnectionString("equipiqdb")
            ?? throw new InvalidOperationException("The connection string 'equipiqdb' is missing.");

        services.AddDbContext<EquipIQDbContext>(options =>
            options.UseSqlServer(connectionString, sql => sql.EnableRetryOnFailure()));

        // The DbContext is also our Unit of Work (one instance per request).
        // DbContext already has a SaveChangesAsync(CancellationToken), which satisfies the interface.
        // Later we will override SaveChangesAsync to add domain event dispatching, so we need to register the DbContext as IUnitOfWork.
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<EquipIQDbContext>());
        services.AddScoped<IWorkOrderRepository, WorkOrderRepository>();

        // The real clock. Tests swap in a fixed one.
        services.AddSingleton(TimeProvider.System);

        return services;
    }
}