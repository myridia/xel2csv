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

```sh
./xel2csv.bin --help
./xel2csv.bin update_0_134412042057750000.xel > test.csv
./xel2csv.bin *.xel > all.csv
```

Output columns:

`utc_time,event_name,username,client_app,session_id,statement,batch_text,sql_text`

## Website

Static project page: `pages/public/index.html`.

## Notes

- Uses `Microsoft.SqlServer.XEvent.XELite` to read the binary `.xel` format.
- Build requires the .NET SDK on the host; the agent does not build.
