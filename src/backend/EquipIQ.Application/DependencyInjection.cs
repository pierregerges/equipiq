using EquipIQ.Application.Common.DomainEvents;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace EquipIQ.Application;

public static class DependencyInjection
{
    /// <summary>Registers everything the Application layer needs.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Finds every validator in this project automatically.
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);


        services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

        // Register every IDomainEventHandler<> found in this project (a new handler needs no extra wiring).
        var handlerInterface = typeof(IDomainEventListener<>);
        var handlerRegistrations = typeof(DependencyInjection).Assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false })
            .SelectMany(type => type.GetInterfaces(), (implementation, service) => (implementation, service))
            .Where(pair => pair.service.IsGenericType && pair.service.GetGenericTypeDefinition() == handlerInterface);

        foreach (var (implementation, service) in handlerRegistrations)
        {
            services.AddScoped(service, implementation);
        }
        return services;
    }
} 