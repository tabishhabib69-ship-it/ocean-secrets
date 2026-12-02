#!/bin/bash
EXE="C:/Users/hp/oceanSecrets/Builds/Windows/Benchmark_Before_Dev"
B="loc=1,2,4,6;warm=3;sample=6"
./run_variant.sh "$EXE" v_base "$B"
./run_variant.sh "$EXE" v_aniso0 "$B;aniso=0"
./run_variant.sh "$EXE" v_shadowoff "$B;shadowCastersOff=1"
./run_variant.sh "$EXE" v_shadow25c2 "$B;shadowDistance=25;cascades=2"
./run_variant.sh "$EXE" v_res1024 "$B;shadowRes=1024"
./run_variant.sh "$EXE" v_lightsoff "$B;lightsOff=1"
./run_variant.sh "$EXE" v_opaque0 "$B;opaqueTex=0"
./run_variant.sh "$EXE" v_hdr0 "$B;hdr=0"
./run_variant.sh "$EXE" v_scale75 "$B;renderScale=0.75"
./run_variant.sh "$EXE" v_terrcol "$B;terrainColliderOff=1"
echo done > sweep1.done
