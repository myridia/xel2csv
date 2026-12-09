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

var files = args.Where(a => a != "--").ToArray();
if (files.Length == 0)
{
    PrintHelp(Console.Error);
    return 2;
}

Console.WriteLine("utc_time,event_name,username,client_app,session_id,statement,batch_text,sql_text");
foreach (var path in files)
{
    if (!File.Exists(path))
    {
        Console.Error.WriteLine("file not found: " + path);
        return 1;
    }

    var xeStream = new XEFileEventStreamer(path);
    await xeStream.ReadEventStream(() => Task.CompletedTask, xevent =>
    {
        Console.WriteLine(string.Join(",",
            Csv(xevent.Timestamp.ToUniversalTime().ToString("o")),
            Csv(xevent.Name ?? ""),
            Csv(Action(xevent, "username")),
            Csv(Action(xevent, "client_app_name")),
            Csv(Action(xevent, "session_id")),
            Csv(Field(xevent, "statement")),
            Csv(Field(xevent, "batch_text")),
            Csv(Action(xevent, "sql_text"))));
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
    output.WriteLine("  -h, --help     Show this help and exit");
    output.WriteLine();
    output.WriteLine("Examples:");
    output.WriteLine("  xel2csv update_0_134412042057750000.xel > test.csv");
    output.WriteLine("  xel2csv session_0_*.xel > all.csv");
    output.WriteLine("  xel2csv *.xel > all.csv");
    output.WriteLine();
    output.WriteLine("Output columns:");
    output.WriteLine("  utc_time,event_name,username,client_app,session_id,statement,batch_text,sql_text");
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
