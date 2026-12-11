# Room 02 — Data Import

**Desktop validation: PASS.** Physical Quest testing, comfort, headset text readability and 72 FPS are **deferred**. No headset connection or deployment was attempted.

Room 02 uses Light Yellow **#FFF0AD** and Cerulean **#159BC4**, with the supplied custom table, slotted import box and stationary sheet stand. The existing Data Import badge replaces the room's plain title. KayKit's decorated shelf and Cozy Cartoon's plant create an intentional reading/storage corner. Interior wall skins preserve the opposite faces of shared walls in neighboring rooms. Original meshes, textures and metadata remain intact; adapted prefabs/materials are separate.

## Interaction

After completing Welcome, enter Data Import. Pick up the Excel sheet using direct or ray grabbing and release it upright in the green outline over the box's top slot. No confirmation button or extra educational task is required.

The socket accepts only this specific released dataset sheet, checks its edge/surface near the opening and visibility, then animates alignment, fitting, insertion and processing. Anchors and collision geometry follow the user's edited holder/box; recovery preserves the authored larger reading size. See [the layout correction report](LayoutFix/Report.md) for current validation. Success publishes the dataset into **AdventureDatasetState**, displays the complete DataFrame, shows green feedback and enables the existing route to Data Cleaning. Only the Cleaning door is newly unlocked. Duplicate imports are rejected. Other rooms' interiors and Welcome logic are unchanged.

The holder is stationary. The sheet is independently grabbable and latches precisely to its home pose on recovery. Drops outside the room/below the floor recover automatically; a sheet resting away from its holder also returns after a short delay. The user can still handle/drop the sheet normally after grabbing it.

## Official data

The reusable **StudentResults.asset** references **student_results.csv**. `StudentDataset.Read()` returns read-only rows and checks every value and its order against the official reference. There are 10 observations, three data columns, two features, one target, six passes and four failures. The displayed row index is excluded from the data representation.

This is a **Unity pedagogical simulation**, not execution of Python or Pandas and not a general Excel parser. The displayed external filename is `student_results.xlsx`; the fixed canonical data is CSV-backed inside Unity. No Python runtime, backend, package upgrade or furniture download was added. The user's Student Pass/Fail dataset supersedes the older breast-cancer dataset plan.

The complete sheet image retains its aspect ratio and UV rectangle. All 40 displayed DataFrame cells (including the display-only index) are checked against the reference. The UI shows exactly:

```python
df = pd.read_excel("student_results.xlsx")
```

## Reused assets

- Custom sources under `Assets/_NeuroForge/Models/table_data_import/`, `Excel_Import_Box/` and `data-paper-stand/`.
- `Assets/_NeuroForge/UI/sheet-data-paper.png` and the existing sharp Import badge derivative from Welcome.
- KayKit: `Assets/_NeuroForge/Models/KayKit_Furniture_Bits_1.0_FREE/KayKit_Furniture_Bits_1.0_FREE/Assets/fbx (unity)/shelf_B_large_decorated.fbx` and its palette texture.
- Cozy: `Assets/Mnostva_Art/Prefabs/Plant_1.prefab`. The already-downloaded Asset Store package was found in the local Unity cache and imported without downloading another pack.
- Existing CharacterController player, input actions, obstruction filtering, XR grabbing, socket framework, LabDoor and floor arrows.

Selected models use separate `Room02*.prefab` derivatives under `Assets/_NeuroForge/Prefabs/Laboratory/`, including generated LOD meshes where appropriate. Original vendor assets are preserved. No additional realtime lights were added. Device performance remains unmeasured.

## Files

Main scene: `Assets/_NeuroForge/Scenes/NeuroForge_Main.unity`.

New runtime scripts, all under `Assets/_NeuroForge/Scripts/Environment/`:

- `StudentDataset.cs` — canonical data parsing/validation.
- `AdventureDatasetState.cs` — published data and once-only import state for subsequent rooms.
- `DatasetSheet.cs` — grab lifecycle and recovery.
- `DatasetImportSocket.cs` — correct-object and alignment validation.
- `DataImportExperience.cs` — insertion, processing, feedback and next-door progression.

Authoring/testing: `Assets/_NeuroForge/Editor/Room02Builder.cs`, `Assets/_NeuroForge/Tests/Room02PlayValidation.cs`. `ValidationInputRecovery.cs` recognizes the new test suite and restores real input after interrupted tests. Do not rerun the builder over an authored room.

Data: `Assets/_NeuroForge/Data/student_results.csv`, `Assets/_NeuroForge/Data/StudentResults.asset`. New visual resources are under `Assets/_NeuroForge/Materials/Room02/` and the named prefab derivatives above. **Files.txt** lists exact created/modified paths, including imported vendor files and metadata. AGENTS.md records the approved scope and official dataset change.

## Actual validation

**99 checks pass:**

| Evidence | Result |
|---|---:|
| `Play-Validation.json` — direct/ray grabbing, stationary holder, recovery, wrong-object rejection, automatic insertion, exact published data and table cells, duplicate prevention, progression, walking, snap and actual T/trigger teleport | **27/27** |
| `Welcome-Regression.json` — existing timed introduction, subtitles, skip/replay, XR Start, progression and safety | **37/37** |
| `Circulation-Validation.json` — actual CharacterController movement against locked/open doors and exterior boundaries, all-room route | **23/23** |
| `Static-Validation.json` — references, custom assets, both packs, exact palette, aspect ratio, stationary holder, badge, scripts/materials, locked defaults, native input cleanup | **12/12** |

Tests use synthetic keyboard/mouse input through XRI and explicit controller/body pose fixtures. Fixture placement is setup, not evidence of locomotion. They do not constitute physical controller certification. Native keyboard/mouse are restored with no orphan test devices. The inherited XR shutdown warning can appear; no compilation errors, runtime exceptions or missing scene references remain.

`Preservation-Validation.json` records baseline source-file hash checks. `Other-Room-Preservation.json` confirms **1,396 serialized blocks** in Welcome and Rooms 03–07 unchanged. Historical Welcome reports/screenshots were restored after regression testing.

## Manual review and limitations

No required Inspector wiring remains. Optional `insertionSound` and `successSound` clips are unassigned because no suitable sounds were supplied; visual feedback is implemented and missing audio is handled safely. No arbitrary placeholder sounds were generated. Physical reach, held-sheet readability and audio/performance need later headset review.

Progress is maintained for the current scene/Play session, as in Welcome; no cross-session save system is introduced. The canonical dataset is accessible to later rooms through the shared state and asset. Later educational missions are untouched.

See `Manual-Validation.md` and `Screenshots/`. The original Unity MCP connector was unavailable; a temporary local Editor adapter used its already-installed executor for actual scene editing and tests, and was removed after validation.

## Preservation and delivery

Baseline commit: **d7ecb5c**. Verified pre-edit snapshot: **C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\R02pre-20261210**.

Final external snapshot: **C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\Room02-20261210**. Its **Backup-Verification.json** records the delivered commit and per-file SHA-256 checks; it includes original assets, metadata, Git history and all four existing APKs. This is outside the project on the same computer. Unity is left saved on Main, outside Play Mode. **Stop after Room 02.**
