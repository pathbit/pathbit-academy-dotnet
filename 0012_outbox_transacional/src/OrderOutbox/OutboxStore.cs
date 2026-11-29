using Microsoft.Data.Sqlite;

namespace OrderOutbox;

public sealed class OutboxStore
{
    private readonly SqliteConnection connection;

    public OutboxStore(SqliteConnection connection)
    {
        this.connection = connection;
        using var command = connection.CreateCommand();
        command.CommandText = """
            PRAGMA foreign_keys = ON;
            CREATE TABLE IF NOT EXISTS Orders (Id TEXT PRIMARY KEY NOT NULL);
            CREATE TABLE IF NOT EXISTS Outbox (
                EventId TEXT PRIMARY KEY NOT NULL,
                OrderId TEXT NOT NULL REFERENCES Orders(Id),
                Acknowledged INTEGER NOT NULL DEFAULT 0);
            CREATE TABLE IF NOT EXISTS Deliveries (
                EventId TEXT PRIMARY KEY NOT NULL, OrderId TEXT NOT NULL);
            """;
        command.ExecuteNonQuery();
    }

    public void PlaceOrder(string orderId, string eventId)
    {
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            INSERT INTO Orders (Id) VALUES ($order);
            INSERT INTO Outbox (EventId, OrderId) VALUES ($event, $order);
            """;
        command.Parameters.AddWithValue("$order", orderId);
        command.Parameters.AddWithValue("$event", eventId);
        command.ExecuteNonQuery();
        transaction.Commit();
    }

    public string DispatchNext(bool loseAck)
    {
        string eventId, orderId;
        using (var read = connection.CreateCommand())
        {
            read.CommandText = "SELECT EventId, OrderId FROM Outbox WHERE Acknowledged = 0 ORDER BY rowid LIMIT 1";
            using var reader = read.ExecuteReader();
            if (!reader.Read())
            {
                return "empty";
            }
            eventId = reader.GetString(0);
            orderId = reader.GetString(1);
        }

        using (var deliver = connection.CreateCommand())
        {
            deliver.CommandText = """
                INSERT INTO Deliveries (EventId, OrderId) VALUES ($event, $order)
                ON CONFLICT(EventId) DO NOTHING
                """;
            deliver.Parameters.AddWithValue("$event", eventId);
            deliver.Parameters.AddWithValue("$order", orderId);
            deliver.ExecuteNonQuery();
        }
        if (loseAck)
        {
            return "ack_lost";
        }

        using var acknowledge = connection.CreateCommand();
        acknowledge.CommandText = "UPDATE Outbox SET Acknowledged = 1 WHERE EventId = $event";
        acknowledge.Parameters.AddWithValue("$event", eventId);
        acknowledge.ExecuteNonQuery();
        return "acknowledged";
    }

    public long CountOrders() => Count("SELECT COUNT(*) FROM Orders");
    public long CountPending() => Count("SELECT COUNT(*) FROM Outbox WHERE Acknowledged = 0");
    public long CountDelivered() => Count("SELECT COUNT(*) FROM Deliveries");

    private long Count(string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        return (long)command.ExecuteScalar()!;
    }
}
