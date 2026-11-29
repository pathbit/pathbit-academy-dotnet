using System.Text.Json;
using Microsoft.Data.Sqlite;
using OrderOutbox;

if (args.Length > 1 || (args.Length == 1 && args[0] is not ("normal" or "lose-ack")))
{
    Console.Error.WriteLine("Usage: dotnet run -- [normal|lose-ack]");
    return 2;
}

var loseAck = args.Length == 0 || args[0] == "lose-ack";
using var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();
var store = new OutboxStore(connection);
store.PlaceOrder("order-42", "event-42");
var first = store.DispatchNext(loseAck);
var pendingAfterFirst = store.CountPending();
var second = store.DispatchNext(loseAck: false);
Console.WriteLine(JsonSerializer.Serialize(new
{
    first,
    pendingAfterFirst,
    second,
    pending = store.CountPending(),
    delivered = store.CountDelivered()
}));
return 0;
