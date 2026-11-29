using Microsoft.Data.Sqlite;
using OrderOutbox;

public class OutboxContracts
{
    [Fact]
    public void FailingToRecordTheEventRollsBackTheOrder()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var store = new OutboxStore(connection);
        store.PlaceOrder("order-1", "event-1");

        Assert.Throws<SqliteException>(() => store.PlaceOrder("order-2", "event-1"));
        Assert.Equal(1, store.CountOrders());
        Assert.Equal(1, store.CountPending());
    }

    [Fact]
    public void RestartResumesAnUnacknowledgedEventWithoutDuplicatingItsEffect()
    {
        var directory = Directory.CreateTempSubdirectory("order-outbox-");
        try
        {
            var settings = new SqliteConnectionStringBuilder
            {
                DataSource = Path.Combine(directory.FullName, "outbox.db"),
                Pooling = false,
            };
            using (var before = new SqliteConnection(settings.ToString()))
            {
                before.Open();
                var store = new OutboxStore(before);
                store.PlaceOrder("order-42", "event-42");
                Assert.Equal("ack_lost", store.DispatchNext(loseAck: true));
                Assert.Equal(1, store.CountPending());
                Assert.Equal(1, store.CountDelivered());
            }

            using var after = new SqliteConnection(settings.ToString());
            after.Open();
            var restarted = new OutboxStore(after);
            Assert.Equal("acknowledged", restarted.DispatchNext(loseAck: false));
            Assert.Equal("empty", restarted.DispatchNext(loseAck: false));
            Assert.Equal(0, restarted.CountPending());
            Assert.Equal(1, restarted.CountDelivered());
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
