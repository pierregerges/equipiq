using EquipIQ.Application.Common.DomainEvents;
using EquipIQ.Core.Common.Interfaces;

using Microsoft.Extensions.DependencyInjection;

namespace EquipIQ.Application.UnitTests;

[TestClass]
public sealed class DomainEventDispatcherTests
{
    [TestMethod]
    public async Task Dispatch_calls_the_listener_registered_for_the_event()
    {
        var listener = new RecordingListener();
        var services = new ServiceCollection();
        services.AddApplication();
        services.AddSingleton<IDomainEventListener<TestEvent>>(listener);
        await using var provider = services.BuildServiceProvider();
        var dispatcher = provider.GetRequiredService<IDomainEventDispatcher>();
        var domainEvent = new TestEvent(DateTimeOffset.UtcNow);

        await dispatcher.DispatchAsync([domainEvent], CancellationToken.None);

        Assert.HasCount(1, listener.Received);
        Assert.AreSame(domainEvent, listener.Received[0]);
    }

    private sealed record TestEvent(DateTimeOffset OccurredAt) : IDomainEvent;

    private sealed class RecordingListener : IDomainEventListener<TestEvent>
    {
        public List<TestEvent> Received { get; } = [];

        public Task Handle(TestEvent domainEvent, CancellationToken cancellationToken)
        {
            Received.Add(domainEvent);
            return Task.CompletedTask;
        }
    }
}