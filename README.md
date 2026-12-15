<img src="xel2csv.svg" alt="xel2csv" width="120">

# xel2csv

Convert SQL Server Extended Events `.xel` files to CSV on Linux.

## Build

```sh
./ask.sh
```

Or directly:

```sh
./build.sh
```

This publishes a self-contained single-file Linux binary and copies it to `./xel2csv.bin`.

## Usage

After installing the `.deb`, the command is `xel2csv`:

```sh
xel2csv --help
xel2csv update_0_134412042057750000.xel > test.csv
xel2csv *.xel > all.csv
```

For a locally published binary, use `./xel2csv.bin` in place of `xel2csv`.

Output is plain UTF-8 text (no binary/NUL bytes). Output columns:

`utc_time,event_name,username,client_app,session_id,statement,batch_text,sql_text,database_name,client_hostname,duration,cpu_time,logical_reads,writes,row_count` first (fixed, always present), then every other action and field found in the input files — actions first, each group sorted by name (e.g. `request_id`, `transaction_id`, `transaction_sequence`). A name that is both an action and a field gets an `action_` / `field_` prefix. Finding the extra columns needs a first pass over the files; `--core` skips it and writes only the fixed columns in one pass.

## Website

Static project page: `pages/public/index.html`.

## Notes

- Uses `Microsoft.SqlServer.XEvent.XELite` to read the binary `.xel` format.
- Build requires the .NET SDK on the host; the agent does not build.
