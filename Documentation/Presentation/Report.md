# Feedback, hand displays, instruction artwork and cartoon doors

**Implemented in NeuroForge_Main, 13 December 2026.** This is a presentation update across the existing rooms, with no new room, mission algorithm, package, NOVA content or headset deployment.

## Feedback

**22 existing feedback/instruction fields** now have a rounded, high-contrast presentation:

| Meaning | Background | Text |
|---|---|---|
| Instruction | Sky blue `#A5DFF5` | Black |
| Success | Green `#168654` | White |
| Error | Red `#C83F4F` | White |

Typography is the original **LiberationSans SDF + LiberationSans SDF - Drop Shadow** preset, bold, with **40 minimum Canvas font size**. Existing larger lettering is preserved. World TextMeshPro and Canvas font units differ, so world labels are converted to a Canvas mirror rather than setting a world font to an enormous literal 40. Numerical graphs, model values, subtitle timing and decorative machine lettering retain their existing presentation.

Original TMP references remain available to mission scripts and tests. Their original renderers are hidden and a `FeedbackPanel` mirrors the current string; inline legacy purple color tags are removed only from the rendered copy. It chooses tone from actual owner state and explicit failure messages. Optional user-deleted labels remain absent. Backgrounds and text do not intercept clicks. Text layout is recalculated when wording, font, width or padding changes, rather than continuously for an unchanged message.

Cleaning stage transitions produce a **four-second green success notice**, which is not immediately erased by the next instruction. Success is observed after the corrected cube returns to its cell or the required row operation really completes. Median cleaning does not announce duplicate completion after just the first pair. Invalid whole-row drops produce a short red “Try again” notice while preserving normal recovery. After the hold, the latest actual instruction resumes.

Styled fields include Welcome completion, Import feedback, surviving Cleaning instructions/badges/progress, EDA feedback, Split status/counters, Training feedback and Evaluation status. Existing static practice/repair/safe-pad explanations also use the style. Training/Evaluation console footers grow below their original top edge so longer feedback avoids the content above them.

## Left-hand handoffs

`Validated XR Player/.../Camera Offset/Left Controller/Left-hand learning displays` contains two read-only world-space canvases. Exact rig ancestors retain their existing names. They follow the existing **Left Controller** transform and face the tracked head; only the UI transform is moved.

- **Compact imported DataFrame:** width **0.30 m**, height approximately **0.198 m**. It reads the actual immutable `AdventureDatasetState.Rows`, retaining all ten ordered imported rows, French feature names, display-only index/Fail-Pass legend and the existing `read_excel` equivalent. Cell/header font is 40. It appears after import in Room 02 and on entry to Cleaning, then dismisses at the first cube/row pickup or accepted Cleaning control action.
- **Compact cleaning handoff:** width **0.28 m**, height approximately **0.134 m**, green/white. On entry to EDA it shows the actual cleaned-row count. It dismisses at the first accepted EDA button action and stays dismissed for the adventure.
- Both hide behind solid geometry or while the left hand is selecting an object. They have **no colliders, buttons or raycast-target graphics**, and do not change hand/head tracking or keyboard/mouse input.

The original wall DataFrame is retained but `DataImportExperience.showWallDataframe` is false in Main. The optional wall completion summary is retained with `CleaningExperience.showWallSummary` false. Data publication and door progression remain outside those display conditions.

The user confirmed this **Import → Cleaning DataFrame, Cleaning → EDA success-card** handoff. No hand UI appears in later rooms.

## Supplied artwork

Original PNG bytes are preserved. Import metadata uses original aspect ratio, transparency and adequate resolution; no image is generated, stretched or painted over.

- `point-press-trigger.png`: Welcome's existing timed start instruction; follows its original visibility timing.
- `pick-up-excel-sheet.png`: initial Import instruction. Once the sheet is held, a sky-blue “Slide it into the blue slot.” prompt replaces it; importing/success remain live feedback.
- `remove-an-incomplete-row.png`: the active optional incomplete-row label. This replaces the visual combined heading/code label; its original text object is retained hidden.
- `drop-whole-row-here.png`: both active whole-row recycler labels.
- `locked.png` / `opened.png`: **12 door sides**, driven by actual `LabDoor.IsLocked`. The original text values still update for compatibility, while their renderers stay hidden. Different PNG aspect ratios are fitted without stretching.

Source directory: `Assets/_NeuroForge/UI/`. Existing room-name badges, posters, layouts, imported models, image textures, models' materials and fonts are preserved.

## Cartoon doors

Six dedicated opaque **URP Unlit** materials in `Assets/_NeuroForge/Materials/Doors/` color the existing slabs and frames. Each frame takes the next palette accent; seams stay white.

| Material | Color |
|---|---|
| `CartoonDoor-1.mat` | Sky blue `#8DD9F3` |
| `CartoonDoor-2.mat` | Yellow `#FFE58A` |
| `CartoonDoor-3.mat` | Light green `#A9E6B4` |
| `CartoonDoor-4.mat` | Pink `#FFB8D6` |
| `CartoonDoor-5.mat` | Light purple `#CDB4FF` |
| `CartoonDoor-6.mat` | Peach `#FFC9A3` |

Unlit coloring prevents lighting from introducing the unwanted dull shade. White walls, global lighting, door geometry, collision and locking guards are unchanged. Font renderers are excluded from door painting. No removed door posts or other user-deleted content was restored.

## Files and adjustment points

New runtime scripts under `Assets/_NeuroForge/Scripts/Environment/`:

- `FeedbackPanel.cs`: styled mirror, semantic tone, timed notices and cached layout.
- `InstructionArtwork.cs`: supplied instruction visibility and Import pickup/insertion presentation.
- `HandLearningDisplay.cs`: actual read-only rows, compact contextual handoffs and first-interaction dismissal.

Small integration changes: `LabDoor.cs`, `DataImportExperience.cs`, `CleaningExperience.cs`, `CleaningPiece.cs`, `CleaningControl.cs`, `CleaningRowCarry.cs`, and `EDA/EDAButton.cs`. They add display configuration, badge refresh or interaction notifications without changing calculations, drop acceptance, recovery or mission completion rules.

Editor: new `UnifiedPresentation.cs` and `PresentationValidation.cs`; `Room07Validation.cs` refreshes the styled renderer before its isolated Editor capture. Main, six new PNG import metadata files, six new door materials, workflow notes and this documentation are included. Unity metadata is retained.

Adjust **FeedbackPanel.fontSize / padding / colors** on an original instruction object; its `Styled instruction and feedback` child is the visible renderer. Adjust hand placement with **HandLearningDisplay.handOffset** and size on `Compact imported DataFrame` / `Compact cleaning handoff` RectTransforms. Door palette changes belong in the new materials' Base Map color. Door artwork is under each door as `Door state artwork 1/2`, with `LabDoor.badgeWidth` controlling size. No mandatory Inspector setup remains. **Do not rerun one-time authoring over later manual edits.**

## Verification

- **33/33 targeted Editor checks pass:** font/preset/contrast, all PNG placements, both door states, actual Cleaning completion timing, median duplicate progression, notice expiry, actual imported rows, actual cleaned count, both first-interaction dismissals, no UI input blockers, tracking preservation and wall occlusion.
- Regression: **29/29 Evaluation** and **35/35 Training mathematical/session** checks pass. Their data and formulas are unchanged.
- **217 existing physics component blocks** and **975 existing transform poses** match baseline **f62f0d9**. Global scene settings, XR/layers/project/package settings, original models, datasets, font assets and ML/cleaning/split algorithms are unchanged (`Preservation.json`).
- Compilation/Console: **zero errors**, no missing scripts. The existing XR Manager shutdown warning remains historical. Main is saved/reopened outside Play, with native keyboard/mouse enabled and no validation devices.
- Preview images are Editor captures. Hand/DataFrame and Evaluation previews use independent fixtures, not the live user adventure. Old Room 07 historical artwork captures were retained; the updated regression preview is `Evaluation-Regression.png` here.

**Pending manual approval:** actual simulator grab/click dismissal, text readability, visual overlaps from the user's positions, hand reach and physical Quest comfort/performance. No headset or final interactive test is claimed. Existing APKs are historical; no new Android build was requested.

## Preservation

Baseline **f62f0d9** preserves the six supplied PNGs and the saved scene. Final validated changes are committed separately. External backup destination: `C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\UI-1213-1743`. The backup verifies source SHA-256 hashes, original assets, all Git history and existing APKs; its `Backup-Verification.json` records completion. No remote publication or further-room work.
