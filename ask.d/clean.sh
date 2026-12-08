#!/bin/sh
# id: 4
# group: XEL2CSV
# desc: Clean - remove build artifacts

ROOT=$(cd "$(dirname "$0")/.." && pwd)
cd "$ROOT" || exit 1

rm -rf xel2csv/bin xel2csv/obj xel2csv.bin xel2csv.exe
printf "...cleaned\n"
