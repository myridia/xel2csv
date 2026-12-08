using Microsoft.SqlServer.XEvent.XELite;

if (args.Length == 0)
{
    Console.Error.WriteLine("usage: xel2csv <file.xel> [...] > out.csv");
    return 2;
}

Console.WriteLine("utc_time,event_name,username,client_app,session_id,statement,batch_text,sql_text");
foreach (var path in args)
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

static string Field(IXEvent xevent, string name)
{
    return xevent.Fields.TryGetValue(name, out object? value) ? value?.ToString() ?? "" : "";
}

static string Action(IXEvent xevent, string name)
{
    return xevent.Actions.TryGetValue(name, out object? value) ? value?.ToString() ?? "" : "";
}

static string Csv(string value)
{
    if (value.Contains('"') || value.Contains(',') || value.Contains('\n') || value.Contains('\r'))
    {
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
    return value;
}
