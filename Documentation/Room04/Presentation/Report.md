# Room 04 machine presentation

**Latest adjustment:** white graph panels now appear only after the corresponding graph button is used. See [Background-Visibility.md](Background-Visibility.md) for behavior and verification limits; the test counts below predate this small adjustment.

The existing machines and educational logic are preserved. This update changes Room 04 presentation only, following the requested colors and compact rounded labels.

## Appearance

- **Statistics:** Minimum, Mean and Maximum captions sit above the original icons. Rounded **#1B424B** plaques use white lettering for contrast. The existing numerical strips remain separate. Study Hours, Absences and Analyze use rounded **#FDE6CA** backgrounds and dark **#1B424B** text. The feedback plaque, including **Finish Data Cleaning first**, uses **#156D72** with white text.
- **Distribution:** Study Hours, Absences and Results use the same rounded beige labels. Both numeric histograms retain contiguous bins: **Study Hours cyan #26B5C5**, **Absences purple #9575CD**. Results retains green Pass / red Fail. An opaque white rounded panel backs the actual live graph, axes, counts and interval labels.
- **Relationships:** Start uses the same beige treatment. The scatter origin is lowered from machine-local **Y=1.15m to Y=0.70m**, at the upper projection area. Its plane moves forward to **Z=-0.48m** to clear the opaque supplied hologram mesh. A compact white rounded panel backs the graph and legend. Data coordinates and the selection plane remain coincident; spheres are not displaced to create a false third dimension.
- Operational labels have **4px horizontal padding** in their 1000-units-per-metre Canvas, equivalent to **4mm per side** before parent scaling. Icon captions use 2px. The existing rounded XRI sprite and original **LiberationSans SDF / Drop Shadow** font material are reused. No font, texture or source mesh is regenerated.
- Graph lettering has explicit Canvas ordering above its backing, so rotated vertical axis titles stay readable. Decorative backgrounds have no colliders, raycast targets or input components. Invisible physical-button hit zones remain unchanged.

## Files

- `Assets/_NeuroForge/Scenes/NeuroForge_Main.unity`: targeted labels, plaques, white panels, local chart positions and material reference.
- `Assets/_NeuroForge/Scripts/Environment/EDA/EDAExperience.cs`: separate Absences histogram material reference.
- `Assets/_NeuroForge/Scripts/Environment/EDA/EDADistributionStation.cs`: choose that material for Absences only; preserve the previous material as a safe fallback.
- `Assets/_NeuroForge/Scripts/Environment/EDA/EDAVisual.cs`: draw graph text above its own background.
- `Assets/_NeuroForge/Materials/EDA/AbsencesHistogram.mat` and metadata: one small URP Unlit material; no new dependency.
- `Assets/_NeuroForge/Editor/Room04Presentation.cs` and metadata: explicit targeted authoring and inspection helper. Does not run automatically or reconstruct a room. Do not rerun it over later Inspector edits without intending to restore these specific presentation settings.
- `Assets/_NeuroForge/Tests/Room04PlayValidation.cs`: retain actual XRI input tests and add per-view material and decorative-background checks.
- `Documentation/Room04/Report.md` and `AGENTS.md`: link the presentation report and preserve the new authoring constraints for future work.
- This directory contains the new evidence and screenshots. Historical implementation evidence in the parent directory is retained.

## Preservation and validation

Your scene edits were saved first in local commit **a611c8e**. This includes your existing poster sizes/positions and label adjustments. They are retained.

`Preservation.json` compares **2,737 existing serialized blocks outside Room 04**, the four global scene settings, all **56 serialized records across seven invisible button zones**, and the authored poster components against that saved baseline. All are unchanged.

`Static.json` records the seven targeted presentation checks. Play reports exercise each cleaned-data path, all seven physical UI mappings using the actual XRI ray/event path, selection and overlap cycling, calculations, progression, table collision and text fitting. These are **Editor tests with synthetic controller input**, not user or physical-headset confirmations.

| Verification | Result |
|---|---|
| Targeted saved-scene presentation checks | **7/7 PASS**, repeated after saving/reopening Main |
| Mean-path Play Mode | **70/70 PASS** |
| Median-path Play Mode | **70/70 PASS** |
| Drop-incomplete-row Play Mode | **70/70 PASS** on isolated retry |
| Native input cleanup | **3/3 PASS**: native keyboard and mouse enabled; no validation devices |
| Outside-room, global settings, button-zone and authored-poster preservation | **PASS** |
| Existing implementation integration suite | **10/11**; inherited poster aspect-ratio discrepancy described below |
| Compilation / missing scripts | **No Console errors; no missing scripts** |
| Physical Quest / Android build | **Deferred / not run** |

One initial drop-path run stopped at 13 checks, with 9 passing. Its synthetic mouse was disabled and read zero; controller-hand manipulation never activated, so click dispatch failed and the later statistics assertion had no value to read. The exact reason for that fixture interruption is unconfirmed. After the normal cleanup restored native input, an isolated rerun passed all 70 checks without production input changes. This retry does not establish physical controller validation. The inherited XR shutdown warning also remains on leaving Play Mode.

Editor camera captures in `Screenshots/` were visually inspected for rounded plaques, contrasting text, white graph backing, axis-title visibility and lowered scatter placement. These are rendered captures, not a user's in-headset approval. Main was reopened and verified saved, outside Play Mode, after testing.

The inherited full-aspect illustration check in `Integration.json` reports **10/11**, because all three poster rectangles were manually resized before this update and their current aspect ratios differ from the source PNGs. Their source images, authored sizes, positions and appearance are preserved. This is separate from the new live-graph backgrounds and does not indicate a failed interaction or data calculation. No poster sizing correction was applied without a request.

No Android build or hardware test is included. Existing APKs are historical and do not contain these refinements. Quest readability, stereo comfort, reach and performance remain deferred. Human visual approval of the new styling remains pending.

## Manual review

Follow `../Manual-Validation.md` to complete Cleaning and enter EDA with the actual cleaned data. Check the three captions, rounded label contrast, cyan/purple histogram difference, white graph panels and lowered scatter height. Use the same physical buttons and ray-selection controls as before. Stop Play before making Inspector edits.

The verified external source backup is **C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\EDA-Style-1212**. Its `Backup-Verification.json` records SHA-256 checks for every source copy and historical APK, the exact final commit and verification of `Repository.bundle`. No remote publication is performed.
