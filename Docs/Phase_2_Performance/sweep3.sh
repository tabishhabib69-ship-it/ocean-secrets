#!/bin/bash
EXE="C:/Users/hp/oceanSecrets/Builds/Windows/Benchmark_Variants_Dev"
B="loc=1,2,4,6;warm=3;sample=6"
./run_variant.sh "$EXE" w_base "$B"
./run_variant.sh "$EXE" w_fpnossao "$B;rp=P2_FwdPlus_NoSSAO"
./run_variant.sh "$EXE" w_fwd4ssao "$B;rp=P2_Fwd4_SSAO"
./run_variant.sh "$EXE" w_fwd4nossao "$B;rp=P2_Fwd4_NoSSAO"
./run_variant.sh "$EXE" w_fwd4nossao_sh1024 "$B;rp=P2_Fwd4_NoSSAO_Sh1024"
./run_variant.sh "$EXE" w_lightsExterior "$B;lightsOff=Exterior"
./run_variant.sh "$EXE" w_lightsCave "$B;lightsOff=Cave"
./run_variant.sh "$EXE" w_lightsInterior "$B;lightsOff=Interior"
echo done > sweep3.done
