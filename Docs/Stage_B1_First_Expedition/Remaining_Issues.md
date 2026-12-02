# Remaining Issues
- UNVERIFIED: physical keyboard/mouse (E, Esc, Enter on panels) and continuous swim traversal of the cave/shipwreck routes.
- The reef sample mesh is half embedded in the seabed (visual only).
- Phase 1 was not re-run after the last layout-only HUD change (previous run 159/159).
- Pickups need the player within 3.2 m (swim close/above the item; guidance shows the distance).
- Unity did not register a new Editor script file, so the B1 setup code lives inside `StageASetup.cs` (cosmetic).

## Stage B2 prerequisites
- Oxygen system (HUD O₂ slot already reserved).
- Repair-part pickups (reuse `CollectiblePickup`).
- Stage C analysis / power-failure trigger on flag `analysis.interrupted`.
- Manual traversal check of the 5 sample routes.
