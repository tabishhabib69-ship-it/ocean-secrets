#!/bin/bash
EXE="C:/Users/hp/oceanSecrets/Builds/Windows/Benchmark_Before_Dev"
B="loc=1,2,4,6;warm=3;sample=6"
./run_variant.sh "$EXE" v_shadow25c2 "$B;shadowDistance=25;cascades=2"
./run_variant.sh "$EXE" v_lightsoff "$B;lightsOff=1"
./run_variant.sh "$EXE" v_scale75 "$B;renderScale=0.75"
./run_variant.sh "$EXE" v_base_again "$B"
echo done > sweep2.done
