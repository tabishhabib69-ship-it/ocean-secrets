#!/bin/bash
EXE="C:/Users/hp/oceanSecrets/Builds/Windows/Benchmark_After_Dev"
./run_variant.sh "$EXE" after_run1 "warm=4;sample=10"
./run_variant.sh "$EXE" control_origtier "warm=4;sample=10;quality=1"
./run_variant.sh "$EXE" after_run2 "warm=4;sample=10"
echo done > sweep5.done
