# Room 03 — Data Cleaning Lab

**Latest delivery:** [illustrations, corrected median model and row-carry usability fixes](Fixes/Report.md). The report below records the original implementation; the fixes report contains current interaction behavior, evidence and Inspector settings.

**11 December 2026. Room 03 only. Desktop automated/Editor validation: PASS, subject to the attached final evidence. Human visual/usability review: pending. Physical Quest, Android build and 72 FPS validation: deferred/unperformed for this change.**

Four independent workstations use mint **#D5F2E3**, coral **#EF967C**, cream **#FFF5E4**, teal **#216D65** and warm yellow for the active step. Each has a separate table, supplied mission badge, contextual instructions, Python example, interaction tools and progress feedback. The central DataFrame has 12 imported row trays, non-editable stable indices and 36 independent TMP-labelled cubes. Rounded, padded panels back every displayed label. Clear east/west circulation and the original XR rig/safety remain in place.

The activity is deliberately simple: **repair a value → fix a number → recycle duplicate rows → recycle impossible hours**. Finished operations advance automatically. No new NOVA dialogue, voice, subtitles, audio logic, Python runtime, package upgrade, generated/downloaded art or EDA redesign was introduced.

## Data decisions

The original `StudentResults.asset`, CSV and imported `AdventureDatasetState.Rows` remain unchanged. `CleaningPractice` builds a separate, mutable copy containing the exact supplied 12 ordered records: quoted string **"8,0"** at record 5/Study Hours, **None** at record 10/Absences, invalid **60** at record 11/Study Hours, and record 12 duplicating record 2. Stable record IDs and column identifiers remain distinct from ML features. Physical objects and labels read this state; deleting a row reflows the remaining trays without renumbering identities.

**Corrected expected mean:** the supplied absence values sum to **41**, so the calculation is **41/11 = 3.727272…**, displayed **3.73**. The earlier 38/11 expectation contradicts those exact rows. Source values were preserved; statistics are calculated from the current non-missing values with full double precision.

**Approved median clarification:** median is **3**, making record 10 equal to record 3, **(4,3,1)**. The user explicitly approved dynamically removing one record from **each** duplicate group. The duplicate mission stays active until none remain; it does not hardcode a pair count or final size. Expected final counts for this input are mean **10**, median **9**, drop-incomplete **9**.

## Logic and progression

- Mean/median imputation excludes missing Absences and updates the real practice value. Dropping the whole incomplete row is the alternative. Only one strategy can be executed.
- Format conversion replaces comma with dot and uses invariant-culture floating-point parsing. The corrected numeric cube moves to the visible output tray.
- Imputation and conversion advance only after the corrected cube reaches its original record/column. Recovery can also return a lost corrected cube to that actual home cell.
- Duplicate detection compares the three data values, excluding the index. Either member can be removed, including either member of the median-created pair. Exactly one of each unique record remains.
- Invalid hours use the explicit **0–24 hours/day** rule; the instruction distinguishes impossible data from merely unusual values.
- Final validation rejects missing/non-numeric features, duplicate records, negative/non-finite absences, non-finite/out-of-range hours and non-binary targets.
- `AdventureDatasetState.PublishCleaned` publishes a once-only immutable snapshot as **CleanedRows**. Each row retains its stable ID, double-precision StudyHours/Absences and binary Result. The original **Rows** property remains the imported reference. Future EDA must use **CleanedRows** and calculate from those actual values; no later-room algorithms/charts were implemented in this scope.
- Only Door 03 to EDA is newly unlocked after validated publication. Later doors remain locked.

## Models, prefabs and interaction zones

The six supplied ZIP archives were retained and extracted into separate folders under `Assets/_NeuroForge/Models/Room03Sources/`. Original source FBX/PNG files remain separate from URP materials, LOD meshes and adapted prefabs. Existing asset adaptation code was reused. No assets were downloaded or AI-generated.

Reused custom sources: Missing Value Converter, Format Converter, Recycling Bin, Mean Button, the archive named `median_button.zip`, and Row Tray. The last button archive actually contains `Meshy_AI_Comma_to_Decimal_Converter…`; its blank-display visual is reused with clear **MEDIAN** and **COMMA → DOT** UI labels. No nonexistent separated mesh parts were assumed.

Furniture comes from the existing custom Room02Table derivative, KayKit Room02Bookshelf and Cozy Cartoon Room02CozyPlant. Supplied `missing_values.png`, `format_converter.png`, `remove_duplicates.png`, `handle_outliers.png` and **Badge 03** retain their image proportions. `CleaningBadge.shader` removes the supplied near-black matte only at display time; original PNG bytes are unchanged. The existing XRI **Round Radius 4** sprite supplies rounded panels.

Functional parent prefabs: **Room03RepairStation**, **Room03FormatStation**, **Room03RowRecycler**, **Room03MeanButton**, **Room03MedianButton**, **Room03FormatButton**. Visual-only derivatives remain separate. Recycler is reused for incomplete rows, duplicates and invalid hours, with an operation assigned per instance.

Machine children include **InputSocket**, **InputSnapPoint**, **OutputZone/OutputSnapPoint**, **OutputSpawnPoint**, **RowInsertionZone**, **ButtonInteractionZone**, **GrabAttachPoint**, **InstructionPanelAnchor** and **FeedbackAnchor** where applicable. Compound colliders leave visible openings accessible. Six machine input/output/recycle sockets plus 36 original-cell sockets use real XRI selection and trigger overlap. The recycler's broad trigger includes the offset ROW handle, while a separate center-distance check requires the released record near the actual opening.

Only released, compatible pieces snap. Valid sockets highlight on approach. Cubes temporarily fit machine openings and regain their original reading size on pickup/home return. Rows align, fit and feed into the recycler. Home/docked pieces use stable kinematic poses; lost or resting-away pieces recover. Explicit collider lists and select filters prevent parent-tray/child-cube selection conflicts. Incorrect objects and inactive/completed operations cannot change data. Line-of-sight checks and the existing obstruction filter preserve room boundaries.

All required scene references are assigned. **No Inspector setup is needed to test Main.** Standalone functional prefab templates deliberately omit their scene-specific `CleaningExperience` reference; bind it if creating another instance later. Do not rerun the one-time builder over authored work.

## Evidence and preservation

See the JSON reports in this directory for exact check names and evidence, plus `Screenshots/` for actual Play Mode captures. Automated selection uses synthetic simulator input and controlled poses; UI tests invoke actual Button listeners and XRI physical-button selection. These are not human usability or physical headset results.

| Suite | Result |
|---|---:|
| Cleaning calculations, invariants and all strategies | 37/37 |
| Saved references, rounded/bold UI and URP | 11/11 |
| Mean Play path, grabs/sockets/buttons/recovery/transfer | 29/29 |
| Median Play path, including both duplicate pairs | 30/30 |
| Drop-incomplete Play path | 24/24 |
| Four tables, DataFrame support and bookshelf collision | 6/6 |
| Seven-room circulation, doors and exterior boundaries | 23/23 |
| Room 02 regression, including authored layout recovery/feed | 33/33 |
| Welcome regression | 37/37 |
| **Total automated / Editor** | **230/230 PASS** |

The Room 02 rejection test now creates an independent wrong-object fixture instead of relying on the retired Room 03 NaN placeholder. Room 02 runtime behavior is unchanged. Historical Welcome/Room 02 reports and screenshots were preserved; current regression results are stored here. Final Console verification finds no errors and only the existing uninitialized XR-manager shutdown warning. Required Inspector references are assigned; no further configuration blocks desktop testing.

`Preservation-Validation.json` compares **2,342 serialized scene blocks outside Room 03** with baseline **61ae424**, including Welcome, Room 02, later rooms, architecture and XR player. All are unchanged. `Asset-Preservation.json` checks **1,333** original model/UI/data/package/settings files by SHA-256; all are unchanged. The exact changed/new file inventory is `Files.txt`.

Baseline local commit: **61ae424**. Verified baseline backup: `C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\R03pre-20261211`.

Final verified source/Git/APK backup: `C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\Room03-20261211`. Its `Backup-Verification.json` records the final commit and SHA-256 checks; `Git-Bundle-Verification.txt` records Git history validation. Existing APKs are historical artifacts and do not include this Room 03 implementation.

Main is saved and left outside Play Mode. Native keyboard/mouse restoration and removal of validation devices are recorded in `Final-Editor-State.json`. Quest hardware is unavailable; no connection or deployment was requested. Stop after Room 03 and await approval before EDA implementation.
