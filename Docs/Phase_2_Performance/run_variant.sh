#!/bin/bash
# usage: run_variant.sh <exeDir> <tag> "<opts>"   (runs the standalone dev build, 1280x720 windowed, writes raw/bench_<tag>_*)
EXE="$1"; TAG="$2"; OPTS="$3"
RAW="C:/Users/hp/oceanSecrets/Docs/Phase_2_Performance/raw"
rm -f "$RAW/bench_${TAG}_log.txt"
"$EXE/OceanSecrets.exe" -screen-width 1280 -screen-height 720 -screen-fullscreen 0 -oceanbench "$TAG" -benchopts "$OPTS" -benchout "$RAW" -logFile "$RAW/player_${TAG}.log" > /dev/null 2>&1 &
for i in $(seq 1 90); do [ -f "$RAW/bench_${TAG}_log.txt" ] && break; sleep 5; done
sleep 3
