#!/bin/sh
# id: 1
# group: XEL2CSV
# desc: Build - publish linux-x64 single file and copy to repo root

ROOT=$(cd "$(dirname "$0")/.." && pwd)
cd "$ROOT" || exit 1

printf "...Publishing xel2csv (linux-x64)\n"
dotnet publish xel2csv/xel2csv.csproj -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true || exit 1
cp xel2csv/bin/Release/net10.0/linux-x64/publish/xel2csv xel2csv.bin || exit 1
printf "...Copied to %s\n" "$ROOT/xel2csv.bin"
