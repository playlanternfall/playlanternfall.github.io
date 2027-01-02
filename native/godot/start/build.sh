#!/bin/sh
# sh build.sh where/to/put/Lanternfall.exe
set -e; cd "$(dirname "$0")"; P=${P-x86_64-w64-mingw32-}; "${P}windres" app.rc -O coff -o app.res; ${P}g++ -std=c++17 -O2 -s -municode -mwindows -static -Wall -Wno-misleading-indentation -Wno-missing-field-initializers -o "$1" start.cpp app.res -lgdiplus -lwinhttp -lbcrypt -lshell32 -lshlwapi -lgdi32 -ldwmapi -lole32 -ladvapi32; rm -f app.res
