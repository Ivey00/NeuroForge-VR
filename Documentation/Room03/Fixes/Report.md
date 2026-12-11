# Room 03 — illustrated learning and reliable row carrying

**11 December 2026. Automated/Editor validation: PASS, with results in the adjacent JSON reports. Physical headset usability, reach, comfort and readability: pending. No physical Quest test, Android rebuild/deployment or performance claim is made.**

This change fixes the reported distant, oversized, collision-prone row handling; replaces the incorrect median visual with the supplied model; and integrates the supplied illustrations. It preserves the authored room layout, dataset, educational logic, other rooms, NOVA and XR player/controller configuration.

## Row interaction — shared implementation

`CleaningRowCarry` is an **XRI grab transformer**, registered only on generated whole-row interactables. Ray selection still uses the original range. Holding distance is calculated separately from the controller's actual ray origin, not its distant raycast attachment point. Over a short transition the whole record moves near the controller and scales down, including its three values and index. The enlarged ROW tab remains independently selectable from individual cubes.

Rows use kinematic movement and no gravity while carried. Their existing detection colliders remain **enabled**, temporarily becoming triggers; the three attached cubes also become triggers and follow the row. Furniture cannot physically eject the record or cancel an already-held row. Initial selection requires a clear view, and release validation checks visibility and head safety. The avatar CharacterController, global collision matrix, ray range and cube handling remain unchanged.

Each bin exposes an axis-aligned-to-bin release box. A compatible held record highlights the bin. On release, the shared handler validates the active operation and row identity before aligning, shrinking and feeding the record into the bin. XRI trigger handling and the deferred release path both use the same operation/consumption guards; a record is processed once.

### Changed implementation

| File / asset | Role |
|---|---|
| `Scripts/Environment/CleaningRowCarry.cs` | New shared row transformer, temporary family parenting/trigger mode, safe recovery and settings |
| `CleaningPiece.cs` | Carry/recovery coordination and parent/child selection guards |
| `CleaningExperience.cs` | Runtime row setup, validated release routing, tunable insertion timing, compact feedback, optional lights and sprite completion icons |
| `CleaningSocket.cs` | Forgiving row acceptance, returning/wrong-type rejection and held-row highlighting |
| `Editor/Room03UsabilityFix.cs` | Targeted authored-scene/image/model adaptation and saved checks; no room rebuild |
| `Editor/Room03Validation.cs` | Required feedback-reference checks with optional decorative bulbs |
| `Tests/Room03RowCarryPlayValidation.cs` | Repeated real-ray/controller trajectory checks |
| `Tests/Room03PlayValidation.cs` | Natural held-row fixture movement, guarded releases and updated visual capture |
| `Scenes/NeuroForge_Main.unity` | Pictures, median visual, preserved bindings, settings and feedback icons |
| `Prefabs/Laboratory/Room03MedianButton.prefab` | Correct supplied visual inside the existing functional button |
| `Room03CorrectMedianVisual*`, derived materials/texture/LODs | Adapted provided median model |
| `Materials/Room03/Illustrations/` | Five unchanged-pixel display copies and import metadata |

Paths above are relative to `Assets/_NeuroForge/` unless a basename follows the same folder. `Files.txt` is the exact inventory, including source art/archive preservation, documentation and metadata.

Wrong or outside-zone releases smoothly return to the correct home pose and exact authored scale. Cube parents, independent grab state and original collider trigger flags are restored. Returning rows are excluded from recycler acceptance, preventing accidental deletion while the recovery path crosses a bin. Cube selection is blocked while its row is carried or recovering. No dataset values are modified by scaling, movement or recovery.

### Inspector defaults

| Location / setting | Default |
|---|---:|
| Data Cleaning Experience → Row Interaction → Controller Distance | 0.45 m |
| Held Scale | 0.60 of authored size |
| Approach Duration | 0.22 s |
| Return Duration | 0.25 s |
| Release Grace | 0.10 s |
| Recycle Duration | 0.65 s |
| Each RowInsertionZone → Row Drop Half Extents | 0.45 × 0.35 × 0.40 m |

Runtime rows have a centered **GrabAttachPoint** and explicit collider/transformer registrations. Settings are shared through the serialized Room Interaction object so they can be tuned before Play. The bin trigger remains intact. Only a successfully consumed family disables colliders for its insertion animation.

## Illustrations and correct code

The large text instruction cards now give way to four **2.05 m** full-proportion supplied pictures, plus a **1.65 m** optional incomplete-row illustration on the adjacent wall in the Missing Values area. Dynamic status remains in compact rounded panels, alongside live progress, current-step highlighting, completion checks and success feedback. The old static optional-drop text card is inactive. Python remains visible and correct, including dynamically selected mean/median code.

| Activity | Supplied source in `Assets/_NeuroForge/UI/` |
|---|---|
| Missing values | `Gérer les données manquantes — Étape 4.png` |
| Format conversion | `Nettoyage des données _ structure corrigée.png` |
| Duplicates | `Nettoyage des données _ doublons supprimés.png` |
| Impossible values | `Filtrer les valeurs aberrantes.png` |
| Optional incomplete-row removal | `Validation et standardisation des données.png` |

The overview-style sources used for conversion and incomplete rows include several operations; the actual station and current action remain identified by the live badges/status. Printed illustration chapter numbers/examples are not live mission state. Original PNG pixels and metadata are preserved. Display copies under `Materials/Room03/Illustrations/` preserve NPOT dimensions, aspect ratio, full UVs, mipmaps and clamp, with Android ASTC 4×4 import settings. No image is stretched, cropped or regenerated. Rounded mounts frame the images without clipping them.

The supplied outlier image incorrectly uses `dropna()`, and the conversion overview contains unrelated/incorrect example code. Native rounded code overlays cover those code regions and show this adventure's correct conversion and **0–24 hours/day** filter. A short correction explains that unusual is not always wrong. The original image files remain untouched.

The overlays use explicit foreground canvas order so artwork cannot cover the corrections from another viewing angle. Completion badges use the existing XRI **Checkmark.png** sprite instead of an unsupported font character. The legacy cube/button test fixture now checks selection before issuing SelectExit, avoiding duplicate-release assertions; this is a fixture correction, not a change to cube handling.

## Correct median model and preserved authored edits

The provided `Models/median_button_2.zip` is retained and extracted under `Models/Room03Sources/median_button_2/`. Its FBX and accompanying textures are imported; the existing adapter creates **Room03CorrectMedianVisual**, URP material/base-texture derivatives and LOD meshes. The model is fitted to the existing button station and faces the user.

Only the old visual renderers/LOD are retired. The existing functional root, GUI button, physical **ButtonInteractionZone**, colliders, event components and scene references remain. **15 serialized button/control/collider blocks are unchanged**, checked against authored baseline **8c89646**. The new purple median visual is also stored in the existing **Room03MedianButton** functional prefab. No replacement model was generated.

The Editor initially contained unsaved edits; these were explicitly saved and committed before tool-driven scene changes. The removed decorative station bulbs were preserved as removed. Their stale optional references previously caused an exception during feedback updates; progress now works without them, using the current/completed badge backgrounds. No furniture or other-room content was rebuilt.

## Verification

`Row-Carry-Play.json` records **57/57** focused checks using real XRI raycasts and synthetic simulator grip. The test moves only the controller/player fixtures, not row rigidbodies, and does not force selection. It includes **three repeated incorrect drops**, **three repeated outside-zone drops**, dragging through a table, near-controller distance/scale, values/collider preservation, highlight-before-release, and offset releases successfully recycling incomplete, duplicate and impossible-value rows. Ray range remains unchanged. No invalid record is removed; actual cleaned data reaches EDA once.

Full mean, median and drop workflows also exercise cubes, input/output sockets, UI/physical button events, row grabbing, recovery, duplicates, progression and final dataset publication. Across these workflows and the focused suite, **11 records are successfully recycled** across all three recycling station types. These are repeatable Editor/simulator results, not proof of physical headset comfort.

`Static-Fixes.json` checks the five displayed source images, actual world-space aspect/size, source-copy integrity, import settings, compact feedback, code corrections, median bindings and exposed settings. The saved Main is reopened for validation. `Validation-Summary.json` contains current suite totals. Screenshots are actual Unity renders in the parent `Screenshots/` directory.

| Current automated / Editor suite | Result |
|---|---:|
| Repeated real-ray row carrying/recycling | 57/57 |
| Illustrated UI, model, bindings and settings | 11/11 |
| Educational calculations and state guards | 37/37 |
| Required scene references and UI/URP | 11/11 |
| Mean complete workflow | 29/29 |
| Median complete workflow | 30/30 |
| Drop-incomplete complete workflow | 24/24 |
| Player furniture collisions | 6/6 |
| Circulation/doors/exterior boundaries | 23/23 |
| Room 02 regression | 33/33 |
| Welcome regression | 37/37 |
| **Total** | **298/298 PASS** |

`Scope-Preservation.json` compares **2,342 non-Room-03 scene blocks** with the saved authored baseline: unchanged. `Source-Preservation.json` verifies **1,420 original model/UI/data/package/settings/cleaning-logic files**: unchanged. The exact current-task file inventory is `Files.txt`.

The educational `CleaningPractice` implementation is unchanged: mean **41/11**, median **3**, dynamic duplicate removal (including the median-created pair), and actual immutable cleaned rows for EDA. No EDA algorithms, new audio, packages, Unity upgrades or controller configuration changes were introduced.

## Delivery and remaining validation

No new Inspector binding is required in Main. Native keyboard/mouse restoration, absence of validation devices, Console state, scene save status and required references are recorded in `Final-Editor-State.json`. Unity is left outside Play Mode.

Final Console checks show **no errors or new warnings**; only the existing uninitialized XR-manager shutdown warning remains.

Input/art baseline: **d17e8f0**; saved authored-scene baseline: **8c89646**. Verified pre-fix backup: `C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\R3preFix-1211` (captured before saving the then-unsaved scene; the additional authored edits are preserved by the second Git baseline). Final verified source/Git/APK backup: `C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\R3fix-20261211`. Its manifest identifies the final commit and hashes; four existing APKs are historical, not rebuilt with these fixes.

**Pending:** physical controller/hand comfort, controller-relative visual reach, readability from seated/standing positions, perceived release forgiveness and headset profiling. Use `Manual-Validation.md`. Stop after Room 03 review; do not begin EDA without approval.
