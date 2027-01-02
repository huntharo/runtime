// Test web service for thread pool measurements. Framework defaults throughout, except that request logging is off.
// POST /order: parse the order JSON, fetch one fixed-size record from the "database", parse that record, price the order,
// and write the response JSON. The reply is a pure function of the request and the database file.
// ORDERSVC_DB_MODE=file (default): the fetch is an asynchronous read of the local file.
// ORDERSVC_DB_MODE=net: the fetch is a request and reply on a pooled TCP connection to dbstub at ORDERSVC_DB_ADDR.
using System.Buffers;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Win32.SafeHandles;

var builder = WebApplication.CreateBuilder(args);
builder.Logging.SetMinimumLevel(LogLevel.Warning);
var app = builder.Build();

string dbPath = Environment.GetEnvironmentVariable("ORDERSVC_DB") ?? "orders.db";
int recordBytes = int.Parse(Environment.GetEnvironmentVariable("ORDERSVC_RECORD_BYTES") ?? "4096");
SafeFileHandle db = File.OpenHandle(dbPath, FileMode.Open, FileAccess.Read, FileShare.Read, FileOptions.Asynchronous | FileOptions.RandomAccess);
long recordCount = RandomAccess.GetLength(db) / recordBytes;
if (recordCount <= 0) throw new InvalidOperationException("empty database");
string dbMode = Environment.GetEnvironmentVariable("ORDERSVC_DB_MODE") ?? "file";
IPEndPoint? dbAddr = dbMode == "net" ? IPEndPoint.Parse(Environment.GetEnvironmentVariable("ORDERSVC_DB_ADDR")!) : null;
var idleDbConnections = new ConcurrentQueue<Socket>();

app.MapPost("/order", async (HttpContext ctx) =>
{
    // 1. Incoming side: read and parse the request body
    Order? order;
    var reader = ctx.Request.BodyReader;
    while (true)
    {
        var read = await reader.ReadAsync();
        if (read.IsCompleted)
        {
            order = Parse(read.Buffer);
            reader.AdvanceTo(read.Buffer.End);
            break;
        }
        reader.AdvanceTo(read.Buffer.Start, read.Buffer.End);
    }
    if (order is null || order.Items is null) { ctx.Response.StatusCode = 400; return; }

    // 2. Prepare the "database" request and wait for the record
    long index = (long)((ulong)order.Profile % (ulong)recordCount);
    byte[] record = ArrayPool<byte>.Shared.Rent(recordBytes);
    try
    {
        int got = 0;
        if (dbAddr is null)
        {
            long offset = index * recordBytes;
            while (got < recordBytes)
            {
                int n = await RandomAccess.ReadAsync(db, record.AsMemory(got, recordBytes - got), offset + got);
                if (n == 0) break;
                got += n;
            }
        }
        else
        {
            if (!idleDbConnections.TryDequeue(out Socket? connection))
            {
                connection = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
                await connection.ConnectAsync(dbAddr);
            }
            try
            {
                BinaryPrimitives.WriteInt64LittleEndian(record, index);
                await connection.SendAsync(record.AsMemory(0, 8));
                while (got < recordBytes)
                {
                    int n = await connection.ReceiveAsync(record.AsMemory(got, recordBytes - got));
                    if (n == 0) throw new IOException("database connection closed");
                    got += n;
                }
            }
            catch
            {
                connection.Dispose();
                throw;
            }
            idleDbConnections.Enqueue(connection);
        }

        // 3. Deserialize the "database" response and do the work
        Profile profile = JsonSerializer.Deserialize(record.AsSpan(0, got), Json.Default.Profile)!;
        var prices = new Dictionary<string, int>(profile.Prices.Length);
        foreach (Price p in profile.Prices) prices[p.Sku] = p.Cents;

        long subtotal = 0;
        var lines = new Line[order.Items.Length];
        for (int i = 0; i < lines.Length; i++)
        {
            Item item = order.Items[i];
            int cents = prices[item.Sku];
            lines[i] = new Line(item.Sku, item.Quantity, (long)cents * item.Quantity);
            subtotal += lines[i].Cents;
        }
        long discount = order.Member ? subtotal * profile.MemberDiscountBp / 10000 : 0;
        long tax = (subtotal - discount) * profile.TaxBp / 10000;

        // 4. Serialize the service response
        var writer = new ArrayBufferWriter<byte>(512);
        using (var json = new Utf8JsonWriter(writer))
            JsonSerializer.Serialize(json, new Reply(order.Id, order.Profile, lines, subtotal, discount, tax, subtotal - discount + tax), Json.Default.Reply);

        ctx.Response.StatusCode = 200;
        ctx.Response.ContentType = "application/json";
        ctx.Response.ContentLength = writer.WrittenCount;
        if (ctx.Request.Headers.TryGetValue("X-Sequence", out var sequence)) ctx.Response.Headers["X-Sequence"] = sequence;
        await ctx.Response.Body.WriteAsync(writer.WrittenMemory);
    }
    finally
    {
        ArrayPool<byte>.Shared.Return(record);
    }
});

app.MapGet("/info", () => Results.Text(
    $"{{\"procs\":{Environment.ProcessorCount},\"corelib\":\"{typeof(object).Assembly.Location}\",\"mvid\":\"{typeof(object).Module.ModuleVersionId}\"," +
    $"\"fx\":\"{System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}\",\"serverGc\":{(System.Runtime.GCSettings.IsServerGC ? "true" : "false")}," +
    $"\"dbMode\":\"{dbMode}\",\"dbConnections\":{idleDbConnections.Count},\"records\":{recordCount},\"recordBytes\":{recordBytes},\"minWorkers\":{MinWorkers()},\"maxWorkers\":{MaxWorkers()}}}", "application/json"));

app.Run();

static int MinWorkers() { ThreadPool.GetMinThreads(out int w, out _); return w; }
static int MaxWorkers() { ThreadPool.GetMaxThreads(out int w, out _); return w; }

static Order? Parse(ReadOnlySequence<byte> body)
{
    var reader = new Utf8JsonReader(body);
    return JsonSerializer.Deserialize(ref reader, Json.Default.Order);
}

public sealed record Item(string Sku, int Quantity);
public sealed record Order(long Id, int Profile, bool Member, Item[] Items);
public sealed record Price(string Sku, int Cents, int Weight);
public sealed record Profile(int ProfileId, int TaxBp, int MemberDiscountBp, Price[] Prices);
public sealed record Line(string Sku, int Quantity, long Cents);
public sealed record Reply(long Id, int Profile, Line[] Lines, long Subtotal, long Discount, long Tax, long Total);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(Order))]
[JsonSerializable(typeof(Profile))]
[JsonSerializable(typeof(Reply))]
internal sealed partial class Json : JsonSerializerContext { }
