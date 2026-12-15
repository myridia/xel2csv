# AGENTS.md — xel2csv

## What this is
Small .NET CLI tool that converts SQL Server Extended Events `.xel` binary files to CSV on Linux.

## Stack
- C# / .NET 10 (`net10.0`), console app
- `Microsoft.SqlServer.XEvent.XELite` (reads the `.xel` binary format)

## Structure
- `xel2csv/xel2csv.csproj` — project file
- `xel2csv/Program.cs` — reads `.xel` file(s) and writes CSV to stdout
- `ask.sh` + `ask.d/` — task menu (build linux-x64, build win-x64, restore, clean)
- `build.sh` — linux-x64 publish one-liner
- `xel2csv.svg` + `README.md` — logo and usage

## Build
```sh
./ask.sh   # task 1 — publish linux-x64 single file and copy to repo root
./build.sh # same, without the menu
```

Publishes a self-contained single-file binary (`PublishSingleFile=true`, `--self-contained true`) and copies it to `./xel2csv.bin` (or `xel2csv.exe` for win-x64 task). The agent does not build or run.

## Output
CSV columns: `utc_time,event_name,username,client_app,session_id,statement,batch_text,sql_text,database_name,client_hostname,duration,cpu_time,logical_reads,writes,row_count` first (fixed, always present), then every other action and field found in the input files — actions first, each group sorted by name (e.g. `request_id`, `transaction_id`, `transaction_sequence`). A name that is both an action and a field gets an `action_` / `field_` prefix. Finding the extra columns needs a first pass over the files; `--core` skips it and writes only the fixed columns in one pass.

## Conventions
- No comments in code unless asked.
- Builds are run by the user on the host — the agent only edits files.
