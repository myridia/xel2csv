using System.Text;
using Microsoft.SqlServer.XEvent.XELite;

Console.OutputEncoding = new UTF8Encoding(false);

if (args.Length == 0)
{
    PrintHelp(Console.Error);
    return 2;
}

if (args.Any(a => a == "-h" || a == "--help"))
{
    PrintHelp(Console.Out);
    return 0;
}

var coreOnly = args.Any(a => a == "--core");
var files = args.Where(a => a != "--" && a != "--core").ToArray();
if (files.Length == 0)
{
    PrintHelp(Console.Error);
    return 2;
}

foreach (var path in files)
{
    if (!File.Exists(path))
    {
        Console.Error.WriteLine("file not found: " + path);
        return 1;
    }
}

var core = new (string Header, bool IsAction, string Name)[]
{
    ("username", true, "username"),
    ("client_app", true, "client_app_name"),
    ("session_id", true, "session_id"),
    ("statement", false, "statement"),
    ("batch_text", false, "batch_text"),
    ("sql_text", true, "sql_text"),
    ("database_name", true, "database_name"),
    ("client_hostname", true, "client_hostname"),
    ("duration", false, "duration"),
    ("cpu_time", false, "cpu_time"),
    ("logical_reads", false, "logical_reads"),
    ("writes", false, "writes"),
    ("row_count", false, "row_count"),
};

var coreActions = new HashSet<string>(core.Where(c => c.IsAction).Select(c => c.Name));
var coreFields = new HashSet<string>(core.Where(c => !c.IsAction).Select(c => c.Name));
var extraActions = new SortedSet<string>(StringComparer.Ordinal);
var extraFields = new SortedSet<string>(StringComparer.Ordinal);

if (!coreOnly)
{
    foreach (var path in files)
    {
        var scan = new XEFileEventStreamer(path);
        await scan.ReadEventStream(() => Task.CompletedTask, xevent =>
        {
            foreach (var key in xevent.Actions.Keys)
            {
                if (!coreActions.Contains(key))
                {
                    extraActions.Add(key);
                }
            }
            foreach (var key in xevent.Fields.Keys)
            {
                if (!coreFields.Contains(key))
                {
                    extraFields.Add(key);
                }
            }
            return Task.CompletedTask;
        }, CancellationToken.None);
    }
}

var headers = new List<string> { "utc_time", "event_name" };
headers.AddRange(core.Select(c => c.Header));
var used = new HashSet<string>(headers, StringComparer.Ordinal);
var extras = new List<(string Header, bool IsAction, string Name)>();
foreach (var name in extraActions)
{
    var header = used.Contains(name) ? "action_" + name : name;
    used.Add(header);
    extras.Add((header, true, name));
}
foreach (var name in extraFields)
{
    var header = used.Contains(name) ? "field_" + name : name;
    used.Add(header);
    extras.Add((header, false, name));
}
headers.AddRange(extras.Select(e => e.Header));
var columns = core.Concat(extras).ToArray();

Console.WriteLine(string.Join(",", headers.Select(Csv)));
foreach (var path in files)
{
    var xeStream = new XEFileEventStreamer(path);
    await xeStream.ReadEventStream(() => Task.CompletedTask, xevent =>
    {
        var row = new List<string>(columns.Length + 2)
        {
            Csv(xevent.Timestamp.ToUniversalTime().ToString("o")),
            Csv(xevent.Name ?? ""),
        };
        foreach (var c in columns)
        {
            row.Add(Csv(c.IsAction ? Action(xevent, c.Name) : Field(xevent, c.Name)));
        }
        Console.WriteLine(string.Join(",", row));
        return Task.CompletedTask;
    }, CancellationToken.None);
}

return 0;

static void PrintHelp(TextWriter output)
{
    output.WriteLine("xel2csv - convert SQL Server Extended Events .xel files to CSV");
    output.WriteLine();
    output.WriteLine("Usage:");
    output.WriteLine("  xel2csv [options] <file.xel> [...] > out.csv");
    output.WriteLine();
    output.WriteLine("Options:");
    output.WriteLine("  --core         Write only the fixed core columns (single pass, no scan)");
    output.WriteLine("  -h, --help     Show this help and exit");
    output.WriteLine();
    output.WriteLine("Examples:");
    output.WriteLine("  xel2csv update_0_134412042057750000.xel > test.csv");
    output.WriteLine("  xel2csv session_0_*.xel > all.csv");
    output.WriteLine("  xel2csv --core *.xel > all.csv");
    output.WriteLine();
    output.WriteLine("Output columns:");
    output.WriteLine("  utc_time,event_name,username,client_app,session_id,statement,batch_text,sql_text,");
    output.WriteLine("  database_name,client_hostname,duration,cpu_time,logical_reads,writes,row_count,");
    output.WriteLine("  then every other action and field found in the files, actions first, each");
    output.WriteLine("  group sorted by name (e.g. request_id, transaction_id, transaction_sequence).");
    output.WriteLine("  A name used by both an action and a field gets an action_ / field_ prefix.");
}

static string Field(IXEvent xevent, string name)
{
    return Clean(xevent.Fields.TryGetValue(name, out object? value) ? value?.ToString() ?? "" : "");
}

static string Action(IXEvent xevent, string name)
{
    return Clean(xevent.Actions.TryGetValue(name, out object? value) ? value?.ToString() ?? "" : "");
}

static string Clean(string value)
{
    if (value.IndexOf('\0') < 0)
    {
        return value;
    }

    return value.Replace("\0", "");
}

static string Csv(string value)
{
    if (value.Contains('"') || value.Contains(',') || value.Contains('\n') || value.Contains('\r'))
    {
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
    return value;
}
