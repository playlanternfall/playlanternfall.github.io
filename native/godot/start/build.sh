#!/bin/sh
# sh build.sh where/to/put/Lanternfall.exe
set -e; cd "$(dirname "$0")"; P=${P-x86_64-w64-mingw32-}; "${P}windres" app.rc -O coff -o app.res; ${P}g++ -std=c++17 -O2 -s -municode -mwindows -static -Wall -o "$1" start.cpp app.res; rm -f app.res
