# Room 04 — EDA implementation

**Presentation refinement:** rounded beige controls, descriptive statistic captions, distinct histogram colors and the lowered white-backed scatter plot are documented separately in [Presentation/Report.md](Presentation/Report.md). That report also records preservation of the user's later poster edits and current validation results.

**Room 04 is integrated into Main.** Current numerical and interaction evidence is in **Validation-Summary.json** and the adjacent JSON reports. Physical Quest validation remains deferred; no new Android build is included.

## Implemented features

- Descriptive Statistics: clock selects Study Hours, people selects Absences, orange Play calculates min/average/max. Independent feature completion, stale-value clearing, full-precision calculations and compact on-machine readouts.
- Data Distribution: cyan selects Study Hours; orange selects Absences; green selects Results. Actual frequencies, contiguous half-open bins, adjacent histogram bars, separated categorical bars, common data-derived scale, zero-bin support, pooled objects and cancelable growth animations.
- Relationships: orange Start generates one sphere per actual cleaned record, mapped to Study Hours/Absences with Pass green and Fail red. Existing XR UI rays select the nearest true point; one integrated display updates with stable record ID and values. Exact-coordinate overlaps cycle records without jitter. Three distinct inspected records, or all when fewer than three, complete the station.
- Sequential progression, revisitable completed stations, one-time EDA completion and unlocking **Door 04 → Data Split**, independent of NOVA.
- `AdventureDatasetState.CleanedRows` remains the same immutable snapshot throughout. No original-data fallback, dataset split, model, correlation matrix or prediction is implemented.

## Actual files

Runtime under **Assets/_NeuroForge/Scripts/Environment/EDA/**:

- **EDAAnalysis.cs** — validation, descriptive statistics, histogram/category counts, formatting and scale.
- **EDAExperience.cs** — snapshot access, station gating, completion and exit.
- **EDAStatisticsStation.cs**, **EDADistributionStation.cs**, **EDARelationshipStation.cs** — independent station behavior and dynamic visuals.
- **EDAButton.cs** — guarded physical-button UI actions.
- **EDAStudentPoint.cs**, **EDAScatterPointer.cs** — stable record association and XR point selection.
- **EDAVisual.cs** — functional chart geometry and existing-font readouts.

Modified **Assets/_NeuroForge/Scripts/Environment/AdventureDatasetState.cs** adds only the EDA completion flag/method. Existing import/cleaning methods and data publication are preserved. **Assets/_NeuroForge/Tests/ValidationInputRecovery.cs** adds only recognition of Room04Validation-owned devices, so interrupted tests can restore native input without changing XR settings.

Editor-only authoring/validation: **Assets/_NeuroForge/Editor/Room04Assets.cs**, **Room04Builder.cs**, **Room04Validation.cs**. Play validation: **Assets/_NeuroForge/Tests/Room04PlayValidation.cs**. All have visible metadata. The builder refuses to rebuild an already authored EDA root.

Scene: **Assets/_NeuroForge/Scenes/NeuroForge_Main.unity**. New derivatives: **Assets/_NeuroForge/Prefabs/EDA/** (three visual prefabs), **Assets/_NeuroForge/Materials/EDA/** (three textured machine materials and five functional chart materials). Exact delivery paths are listed in **Files.txt**.

## Supplied assets integrated

| Station | Original source folder | Prepared visual |
|---|---|---|
| Statistics | `Assets/_NeuroForge/Models/Statistics-Machine/Meshy_AI_Analytics_Control_Console_20261212_texture_fbx/` | `StatisticsAnalyzer.prefab` |
| Distribution | `Assets/_NeuroForge/Models/Data-Distribution/Meshy_AI_Hologram_Command_Console_20261212_texture_fbx/` | `DistributionVisualizer.prefab` |
| Relationships | `Assets/_NeuroForge/Models/Data-relationship/Meshy_AI_Holo_Data_Pod_20261212_texture_fbx/` | `RelationshipExplorer.prefab` |

Source FBX meshes, color PNGs, normal/metallic/roughness files and ZIPs are retained. The imported FBX material slots had no linked color textures; room-specific URP/Lit materials now reference the original base-color PNGs directly. No image repaint/resampling or mesh simplification was performed. Uniform normalization retains the FBX axis correction and aligns the front toward local −Z.

Original geometry totals **567,180 triangles** across the three machines. This preserves the supplied shape; Quest performance is unprofiled and cannot establish 72 FPS.

Illustrations in **Assets/_NeuroForge/UI/**: **Descriptive-Statistics.png**, **Data-Distribution.png**, **Explore-Relationship.png**. They use white tint, UI/Default rendering, original aspect ratios and no colored backgrounds/frames. Only their import metadata is adjusted for sRGB, mipmaps and non-power-of-two aspect preservation. Source PNG bytes are unchanged.

Reused **Room02Table.prefab** as three room-local instances. No original table or vendor asset is overwritten. Original **LiberationSans SDF.asset** and **LiberationSans SDF - Drop Shadow.mat** are assigned directly, including UNDERLAY_ON. No font/preset duplicates.

## Scene and editable hierarchy

**NeuroForge Laboratory / Seven Rooms / Room 04 - EDA LAB / EDA Experience** contains three stations, tables, machines, invisible buttons, readouts and original posters. The old Room 04 **Station** placeholder is inactive and preserved.

Room-local station positions: Statistics **(-2.1, 0, 1.85)** facing inward; Distribution **(0, 0, -1.5)**; Relationships **(2.1, 0, 1.85)** facing inward. Tables are approximately 2.15 × 1.25 m with 0.74 m tops, fitting the supplied machines without nonuniform machine scaling. Invisible collision tops/legs and machine-body parts retain collision-aware navigation while keeping button faces clear.

Each machine has a root explicitly named **“[machine name] machine (move this root)”**. Move/rotate/scale that root to keep its visual, button zones, readouts and charts together. **Invisible button - Hours / Absences / Analyze / Results / Start** children expose RectTransform position, rotation and size. Surface positions/normals were measured against the actual meshes; see **AssetInspection/Surfaces.json** and the front/back renders.

Chart origins, dimensions, interval/axis label positions, animation durations, scatter sphere diameter/hit radius and readout references are Inspector fields. All required references are assigned; no essential manual setup is left.

## Exact physical mapping

| Machine | Visible physical control | Action |
|---|---|---|
| Statistics | Left turquoise clock | Study Hours |
| Statistics | Centre turquoise people | Absences |
| Statistics | Right orange Play | Analyze |
| Distribution | Left cyan | Study Hours histogram |
| Distribution | Centre orange | Absences histogram |
| Distribution | Right green | Pass/Fail chart |
| Relationships | Orange front-right | Start scatter plot |

Seven invisible world-space UI zones follow their machines. Their Images and all selectable colors are transparent, transitions are None, and they contain no visible Button text. The existing XRUIInputModule and controller rays are reused, with solid-geometry occlusion enabled. Short labels are separate operational annotations beside the original caps, not added visible buttons.

## Data expectations

| Cleaning path | Rows | Pass / Fail | Hours mean | Absences mean | Hours bins | Absence bins |
|---|---:|---|---:|---:|---|---|
| Mean | 10 | 6 / 4 | 4.2 | 202/55 ≈ 3.672727 | 3,3,2,2 | 4,3,3 |
| Median | 9 | 5 / 4 | 38/9 ≈ 4.222222 | 11/3 ≈ 3.666667 | 3,2,2,2 | 4,2,3 |
| Drop row | 9 | 5 / 4 | 38/9 ≈ 4.222222 | 11/3 ≈ 3.666667 | 3,2,2,2 | 4,2,3 |

All paths: Hours min/max 1/8; Absences min/max 0/8. Mean replacement remains **41/11**, not the final Absences column average. These are test expectations only. Production reads actual rows. Values outside the approved bin boundaries produce a visible validation blocker instead of silently disappearing from charts.

## Necessary adaptations and limitations

- The single-mesh hologram surface is opaque in the imported appearance. The functional scatter plot is positioned above it and its header to keep every point visible; the model is unchanged.
- Histogram interval/name labels are placed forward of the original cylinder. Actual-mesh ray checks verify visibility from the normal viewing position. The selected chart name uses its axis label instead of an extra floating title over the poster.
- The supplied posters include illustrative numbers (including an eight-row statistics example), box plots, density and a correlation matrix. They are preserved as supplied with a small **EXAMPLE** caption; the interactive room does not implement those extra topics. Poster values are not live results. The Relationships poster's example trend is not the actual dataset's trend. Review/replacement of the supplied educational artwork is recommended before presenting it as this dataset's results.
- The existing Room 04 badge is moved to the north-left wall to clear the new plot/illustration area. Other room signage and interiors are preserved.
- Supplied illustration resolution is unchanged; headset text clarity, comfort, physical reach and performance remain unverified. No headset connection/deployment was requested.
- No NOVA object, dialogue, audio, animation or gating is added or modified.

## Validation evidence

**Logic.json**, **Static.json**, **Play-Mean.json**, **Play-Median.json**, **Play-Drop.json** record current checks. Play tests use actual XR UI raycasts and synthetic controller inputs/pose fixtures, not forced button event invocation. They cover physical mappings, per-press dispatch, zero duplication, actual furniture collision stops, all statistics/distributions, true scatter positions/colors, student information, selection, distinct-record thresholds, revisiting and unchanged data.

The overlap fixture uses the original practice duplicate pair 2/12 only for isolated selection testing; it never replaces or publishes adventure data. Synthetic input teardown restores native devices; final state is separately recorded. **Scene-Preservation.json** compares existing serialized blocks outside Room 04 plus global scene settings; **Source-Preservation.json** checks the Git baseline. Current aggregate results are in **Validation-Summary.json**.

**290/290 checks pass:** calculations 26, saved-room static 11, mean/median/drop Play 66 each, circulation 23, previous Cleaning-room interactions 29, and input teardown/recovery 3. Early synthetic click runs sometimes reached the correct graphic before the simulator delivered a trigger; the fixture now synchronizes actual hand/press state and records actual UI click dispatch. No runtime controller binding was changed. Native keyboard/mouse are enabled and owned test devices are removed. This does not claim human native-input or physical-controller validation.

Preservation: **2,737 existing serialized blocks outside Room 04** and **four global scene-settings blocks** are unchanged. **2,562 original asset/package/settings paths** are unchanged; the six intentional existing-file changes are Main, shared adventure-state code, validation-device recovery, and the three EDA poster import metadata files. Original model/texture/data files and project/XR settings are unmodified. Console has no current errors; the inherited XR StopSubsystems warning may appear on exiting Play Mode.

Manual desktop instructions are in **Manual-Validation.md**. User visual approval and physical Quest tests remain pending.

## Preservation and backup

The user's authored Main and all supplied assets were preserved first in baseline **bd2bfcc**. No previous-room builder was rerun. Original source assets, metadata and history remain recoverable.

Final external backup destination: **C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\EDA-1212**. Its **Backup-Verification.json** records source/APK SHA-256 checks, verified Git bundle and final commit. Existing APKs are historical and do not contain EDA. See the delivery response for completed backup verification.

**Stop after Room 04. NOVA and other rooms remain outside this delivery.**
