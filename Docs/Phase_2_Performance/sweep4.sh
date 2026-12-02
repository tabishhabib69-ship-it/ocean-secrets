#!/bin/bash
EXE="C:/Users/hp/oceanSecrets/Builds/Windows/Benchmark_Variants_Dev"
B="loc=1,2,4,6;warm=3;sample=6"
./run_variant.sh "$EXE" x_fwd8nossao_sh1024 "$B;rp=P2_Fwd8_NoSSAO_Sh1024"
./run_variant.sh "$EXE" x_fwd8ssaods_sh1024 "$B;rp=P2_Fwd8_SSAOds_Sh1024"
./run_variant.sh "$EXE" x_fwd6ssaods_sh1024 "$B;rp=P2_Fwd6_SSAOds_Sh1024"
./run_variant.sh "$EXE" x_fwd8ssaods_sh2048 "$B;rp=P2_Fwd8_SSAOds_Sh2048"
echo done > sweep4.done
