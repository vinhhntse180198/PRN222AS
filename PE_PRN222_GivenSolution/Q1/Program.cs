using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

var table = StaticPayrollTable();
var wire = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

var gate = new TcpListener(IPAddress.Parse("127.0.0.1"), 5000);
gate.Start();
Console.WriteLine("Employee Server is running on 127.0.0.1:5000");

await EnterRelayLoop(gate, table, wire);

static List<PayrollUnit> StaticPayrollTable() =>
    new()
    {
        new("E001", "Nguyen Van An", "Engineering", 5000),
        new("E002", "Tran Thi Bich", "Marketing", 4500),
        new("E003", "Le Van Cuong", "Finance", 4800),
        new("E004", "Pham Thi Dung", "Engineering", 5200),
        new("E005", "Hoang Minh Duc", "HR", 4300),
    };

static async Task EnterRelayLoop(TcpListener gate, List<PayrollUnit> table, JsonSerializerOptions wire)
{
    while (true)
    {
        var visitor = await gate.AcceptTcpClientAsync();
        _ = ProcessVisitor(visitor, table, wire);
    }
}

static async Task ProcessVisitor(TcpClient visitor, List<PayrollUnit> table, JsonSerializerOptions wire)
{
    var remote = (IPEndPoint)visitor.Client.RemoteEndPoint!;
    var label = $"{remote.Address}:{remote.Port}";
    Console.WriteLine($"Client connected from {label}");
    try
    {
        using (visitor)
        await using (var io = visitor.GetStream())
        {
            var verb = await DrainVerb(io);
            var packet = MaterializeResponse(verb, table, wire);
            await io.WriteAsync(Encoding.UTF8.GetBytes(packet));
        }
    }
    catch
    {
    }
    finally
    {
        Console.WriteLine($"Client from {label} disconnected");
    }
}

static async Task<string> DrainVerb(NetworkStream io)
{
    using var acc = new MemoryStream();
    var slab = new byte[4096];
    int n;
    while ((n = await io.ReadAsync(slab)) > 0)
        acc.Write(slab, 0, n);
    return Encoding.UTF8.GetString(acc.ToArray()).Trim();
}

static string MaterializeResponse(string verb, List<PayrollUnit> table, JsonSerializerOptions wire)
{
    switch (verb)
    {
        case "ALL":
        {
            var full = table.OrderBy(x => x.EmployeeId).ToList();
            Console.WriteLine($"Query: ALL; Returning {full.Count} employees");
            return JsonSerializer.Serialize(full, wire);
        }
        default:
        {
            var slice = table.Where(x => x.Department == verb).OrderBy(x => x.EmployeeId).ToList();
            if (slice.Count > 0)
            {
                Console.WriteLine($"Query: {verb}; Found {slice.Count} employees");
                return JsonSerializer.Serialize(slice, wire);
            }
            Console.WriteLine($"Query: {verb}; Not Found");
            var fault = new BlankTeamReport
            {
                Department = verb,
                Status = "not found",
                Message = "No employees found in this department",
            };
            return JsonSerializer.Serialize(fault, wire);
        }
    }
}

internal sealed record PayrollUnit(string EmployeeId, string FullName, string Department, int Salary);

internal sealed class BlankTeamReport
{
    public string Department { get; set; } = "";
    public string Status { get; set; } = "";
    public string Message { get; set; } = "";
}
