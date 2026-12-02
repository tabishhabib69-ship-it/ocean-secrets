# Ocean Secrets - Unity Export Package (Phase 6B)

Source: OceanSecrets_Phase6A_UnityReady.blend   (Blender 5.2, metres)

## Folders
- Environment/      Terrain_Ocean.fbx, Seabed_SandAndPaths.fbx, Rocks_Natural.fbx
- ResearchStation/  Station_Exterior, Station_Interior, Station_Doors, Station_Furniture, Station_Machinery, Station_LightFixtures
- CoralReef/        Reef_Corals, Reef_SeaweedKelpSeagrass, Reef_Bioluminescent, Reef_RocksAndDecor, Reef_LOD1_Library
- Cave/             Cave_Structure, Cave_Decorations
- Shipwreck/        Shipwreck_Exterior, Shipwreck_Interior, Shipwreck_Debris
- IndustrialZone/   Industrial_Structure, Industrial_Equipment
- MarineLife/       Marine_Life
- GameplayAssets/   Sample_01-05, RepairPart_01-03, OxygenTank_Portable_Master + _Instances, Shark_Hazard_Master (with child parts),
                    Generator_Broken, Generator_Repaired_Visual (start INACTIVE), PowerActivationConsole, PressureHazard_Assets
- Collision/        COL_Terrain_LowPoly.fbx (collider only)
- Textures/         35 baked PNG textures (34 x 512px tiling, 1 x 2048px terrain)
- Manifests/        export_report.json, placement_manifest.json, marker_manifest.json, gameplay_prefab_manifest.json,
                    unity_material_manifest.json, collision_manifest.json, export_settings.json

## How the world is rebuilt
Every environment FBX keeps the WORLD transform of each object (nothing was re-centred). Drop all environment FBX files
into one scene at position (0,0,0), rotation (0,0,0), scale (1,1,1) and the layout matches Blender.
Coordinate conversion Blender->Unity: position (x,y,z) -> (x,z,y). placement_manifest.json lists every object with both values.
Empties (markers) are NOT in the FBX files: create empty GameObjects from marker_manifest.json (names, positions, rotations).

## Import steps in Unity (URP)
1. Copy this folder to Assets/OceanSecrets (keep Textures/ inside the project so file names resolve).
2. In each FBX import setting: Scale Factor 1, Convert Units ON, Import Cameras/Lights OFF, Generate Colliders OFF,
   Materials: Location = Use External Materials (or Use Embedded then remap), Normals = Import.
3. Create URP/Lit materials from Manifests/unity_material_manifest.json:
   - Base Map = base_color_map (tiling: world_meters_per_uv_unit = 2 m, so Tiling = 1; terrain uses its own 0-1 UV, 250 m)
   - Metallic = metallic;  Smoothness = smoothness_unity
   - Emission: enable if emission_strength > 0, colour = emission_rgb (HDR intensity ~ emission_strength)
   - Surface Type: Transparent (Alpha) when surface != "Opaque" (Reinforced_Glass, Specimen_Liquid)
   - Render Face: Both when double_sided_recommended is true (foliage, fan/table corals, fins, shells)
4. Colliders per collision_manifest.json: terrain = COL_Terrain_LowPoly MeshCollider; station walls/floors = MeshCollider or Box;
   cave/ship hull = MeshCollider; pickups = Sphere trigger; hazards/shark = trigger; vegetation and small decor = none.
5. Generator_Repaired_Visual must be disabled (inactive) at start; Generator_Broken active.

## Not verified
Unity import itself has not been tested; a Blender round-trip re-import of all FBX files matched the original positions exactly.
