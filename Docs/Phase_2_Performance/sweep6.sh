#!/bin/bash
EXE="C:/Users/hp/oceanSecrets/Builds/Windows/Benchmark_After_Dev"
./run_variant.sh "$EXE" final_after_run1 "warm=4;sample=10"
./run_variant.sh "$EXE" final_after_run2 "warm=4;sample=10"
./run_variant.sh "$EXE" final_control_origtier "warm=4;sample=10;quality=0"
echo done > sweep6.done
