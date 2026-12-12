# Room 05 — manual Data Split

**Latest button update:** the old invisible orange-tab target is replaced by the supplied **Split-Data-Button.png** graphic on the machine's lower front. Its visible image is now the click target, and the prompt says **Press Split Data**. See [Button-Update.md](Button-Update.md); the original control description below is historical.

**Implemented in the actual Main scene. Final interaction tests are reserved for you, as requested.** Compilation, saved references and scene preservation were checked without entering Play Mode. No functional PASS for the 9-row or 10-row sessions is claimed.

## What changed

The existing SortingMachine, turquoise Train Box, purple Test Box, plinth, authored ramp and architecture are retained. Inspection found prepared placeholder objects, not an existing operational split algorithm. Only the missing sorting behavior and requested presentation were added; no room builder was rerun.

- The Data Tray copies the authored Cleaning frame and reuses **Room03TrayVisual.prefab**, the same cell geometry, index/handle appearance, readable value faces and **CleaningRowCarry** transformer. Each row is one compound XR grab object; its three values cannot be separated. The carrier retains its Cleaning behavior and additionally supports Split rows.
- Rows appear only after **EDAComplete**, from the actual immutable **CleanedRows** snapshot. There is no Excel/CSV reload, practice-data regeneration or recreation of removed records. IDs and full-precision fractional values are preserved; labels display up to two decimals.
- Separate Train, Test and tray-return zones handle released rows. Bins highlight compatible nearby held rows. Valid releases snap into stable slots; failed/full-bin releases return to the last valid location. Returning a row to the tray removes its assignment. Reassignments update both counters atomically, using record IDs rather than value comparisons.
- **Test capacity = ceil(N × 0.30)**; Train receives the remainder. Labels say **target** because rounding can change the actual percentages. No production row count or duplicate count is hardcoded.
- The original orange lower-front machine control has an invisible, transparent XRI UI button. Pressing it validates the complete assignment. Every row must be assigned exactly once, both capacities must be full and no row may still be carried or returning. Only then are read-only **TrainRows** and **TestRows** published and **Door 05 → Model Training** unlocked. Assignments remain editable before this final confirmation and lock afterward.
- `Data-Split.png` is a flat unlit image on the right wall. `Badge-Data-Splitter-of-machine.png` sits above the existing sorter. Their source image bytes are unchanged; import metadata disables power-of-two reshaping. Both retain their aspect ratios, white tint and source appearance. Existing white walls and machine materials/textures are untouched.
- Rounded dark teal/purple counter plaques use white lettering and the exact existing **LiberationSans SDF / Drop Shadow** preset. Old demo blocks, generic START SPLIT control and superseded counter labels are inactive, preserved in the hierarchy. No static educational TMP paragraphs, replacement art, NOVA content, audio, model training or evaluation was added.

## Data and interaction details

`DataSplitAssignment` maintains one destination per source record ID. It checks the destination capacity before modifying membership, so a rejected transfer cannot remove the previous assignment. Train and Test snapshots preserve original source order within each chosen set; there is no random reshuffle. The immutable record objects are shared safely with the original cleaned snapshot, while each output collection is independently read-only.

The boxes retain their original solid walls and bottoms. New acceptance zones are generous **0.98 × 0.90 × 0.98m**, centred above their openings. Docked rows use a configurable **0.45** scale and **0.057m** vertical slot spacing; the tray and held-row behavior reuse Cleaning dimensions/settings. Zones and slot roots are children of their boxes, so they follow authored box transforms.

`Control-Geometry.json` records **10 orange-texture surface samples** on the actual near-LOD mesh. The control zone is aligned in X/Y and surface orientation, with a small forward clearance beyond the existing solid safety envelope to prevent that envelope from blocking UI rays. Its saved machine-local centre is approximately **(-0.05006, 0.21095, -0.54057)**, with a **200 × 110** Canvas rectangle at 0.001 scale. Final aim/reach remains part of your manual test.

The Train and Test destinations never consume each other's records. Future Room 06 must read **TrainRows** for training, and Room 07 must read **TestRows** for evaluation. This task exposes those datasets but does not implement either future lesson.

## Files

Added runtime scripts and their `.meta` files under `Assets/_NeuroForge/Scripts/Environment/`:

- `DataSplitAssignment.cs`: manual membership, dynamic capacities and finalization.
- `DataSplitExperience.cs`: actual-data tray population, snapping, counters, correction and completion.
- `DataSplitRow.cs`: whole-record XR selection and stable recovery.
- `DataSplitZone.cs`: independent acceptance volumes and compatibility highlights.
- `DataSplitControl.cs`: the original physical-control UI action.

Modified existing files:

- `AdventureDatasetState.cs`: immutable TrainRows/TestRows publication, gated by EDA completion.
- `CleaningRowCarry.cs`: optional Split-row adapter; existing Cleaning row settings and behavior retained.
- `Assets/_NeuroForge/Scenes/NeuroForge_Main.unity`: targeted Room 05 integration.
- The two supplied UI images' `.meta` files: aspect-preserving import settings. The PNG files themselves are preserved.
- `AGENTS.md`: current authorization and manual validation policy.

Added Editor helper: **Assets/_NeuroForge/Editor/Room05Integration.cs** and metadata. Its one-time integration command refuses to run over an already integrated room. There is no automatic scene rebuild on project load. The optional **NeuroForge → Room 05 → Export my manual split result** menu writes the current session's precise rows, memberships, capacities and progression to a timestamped JSON file when you choose it during Play Mode.

Evidence and instructions are under **Documentation/Room05/**. `Existing-Objects.json` records the pre-integration authored hierarchy. Editor previews are in `Screenshots/`; they show the static scene before runtime data is populated.

## Verification and remaining work

| Check | Status |
|---|---|
| Unity compilation / Console errors | **Verified: no new errors** |
| Actual Main scene integration, save and reopen | **Verified** |
| Assigned references, original tray and exact typography | **Verified**, `Editor-Checks.json` |
| Supplied image aspect ratios / unlit white tint | **Verified**, `Editor-Checks.json` |
| Missing scripts | **0** |
| Native keyboard/mouse enabled; no validation devices | **Verified** |
| Outside-Room-05 scene and original collider preservation | **Verified**, `Preservation.json` |
| 10-row / 9-row behavior, grabs, capacities and progression | **Not run — your final tests** |
| Previous-room Play Mode regressions | **Not run — your final tests** |
| Physical Quest / Android build | **Not run; hardware deferred** |

The preservation comparison matches **3,007 existing serialized blocks outside Room 05**, **196 original physics components**, **796 original mesh/renderer components** and all **four global scene settings** to the saved baseline. Original models, materials, data, prefabs, XR settings, packages and project settings have no content changes.

No required Inspector assignments remain. The usual inherited XR subsystem shutdown warning is unrelated to this task. User visual approval, readable reach and actual controller performance remain unverified.

Your supplied assets were preserved in baseline **38e24a9**. Baseline **7e258c8** preserves your subsequent saved Main changes, including edits outside Room 05, and Unity's orphan-metadata cleanup for your already-deleted `ground.jpg`. Those authored changes were not undone.

**Scope decisions:** manual assignment explicitly replaces the older automatic stratified/seed-42 concept for this room. The supplied illustration's Python call is educational artwork; this room does not execute Python or reproduce its seeded shuffle. No additional packages or systems were introduced for future rooms. Final tests were intentionally left to you.

Main is saved outside Play Mode. The verified external source/history/historical-APK backup is **C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\R05-1212**; its `Backup-Verification.json` records the exact delivery commit and hashes. Existing APKs are historical and do not contain Room 05.
