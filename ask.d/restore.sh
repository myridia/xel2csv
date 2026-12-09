#!/bin/sh
# id: 3
# group: XEL2CSV
# desc: Restore - dotnet restore

ROOT=$(cd "$(dirname "$0")/.." && pwd)
cd "$ROOT" || exit 1

dotnet restore xel2csv/xel2csv.csproj
