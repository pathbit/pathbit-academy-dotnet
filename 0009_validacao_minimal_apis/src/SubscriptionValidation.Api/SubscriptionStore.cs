using System.Collections.Concurrent;

public sealed class SubscriptionStore
{
    private readonly ConcurrentDictionary<int, SubscriptionReceipt> subscriptions = new();
    private int lastId;

    public SubscriptionReceipt Create(CreateSubscription input)
    {
        var id = Interlocked.Increment(ref lastId);
        var subscription = new SubscriptionReceipt(id, input.Plan!, input.Seats);
        subscriptions[id] = subscription;
        return subscription;
    }

    public SubscriptionReceipt? Find(int id) => subscriptions.GetValueOrDefault(id);
}

public sealed record SubscriptionReceipt(int Id, string Plan, int Seats);
