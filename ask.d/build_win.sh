#!/bin/sh
# id: 2
# group: XEL2CSV
# desc: Build - publish win-x64 single file and copy to repo root

ROOT=$(cd "$(dirname "$0")/.." && pwd)
cd "$ROOT" || exit 1

printf "...Publishing xel2csv (win-x64)\n"
dotnet publish xel2csv/xel2csv.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true || exit 1
cp xel2csv/bin/Release/net10.0/win-x64/publish/xel2csv.exe xel2csv.exe || exit 1
printf "...Copied to %s\n" "$ROOT/xel2csv.exe"
