# Easier row carrying and dropping — 13 December 2026

Scope: **Data Cleaning and Data Split only**, per the user's clarification. Training remains read-only and unchanged. No room builders were run, no new room text was added, and no visual layout, original artwork, data values, XR settings or packages were changed.

## Changes

- Whole rows now smoothly shrink to **40%**, instead of 60%, while carried. Individual cleaning cubes retain their existing interaction.
- A row picked up from a Split box shrinks relative to its **docked size**. With the current 45% dock size, its held size is 18% of the original tray size; previously it grew to 60% of the original size when retrieved.
- Cleaning recyclers accept releases **25 cm farther left, right, front and back, and 40 cm farther above** their previous limits. The original lower boundary stays fixed. Current recycler bounds, relative to the snap point and aligned to the opening: X ±0.70 m, Z ±0.65 m, Y −0.35 to +0.75 m.
- Train and Test boxes receive the same padding. With their current 0.98 × 0.90 × 0.98 m base volumes, acceptance becomes X/Z ±0.74 m and Y −0.45 to +0.85 m around each original zone centre. The Split return tray also receives this padding.
- Padding follows each opening's position and orientation and uses world metres even when an object is scaled. It is a **logical acceptance area**, not an enlarged solid collider. Existing compatible highlighting uses the expanded acceptance checks.
- Correct releases use the existing recycle/docking flow. Invalid rows, inactive missions, full boxes, blocked visibility and drops outside the expanded bounds still reject safely. No dataset or safety guard was removed.

## Files

- `Assets/_NeuroForge/Scripts/Environment/CleaningRowCarry.cs`: smaller default and dock-relative held scale.
- `Assets/_NeuroForge/Scripts/Environment/CleaningSocket.cs`: padded row-only recycler acceptance.
- `Assets/_NeuroForge/Scripts/Environment/DataSplitZone.cs`: padded box/tray acceptance.
- `Assets/_NeuroForge/Scripts/Environment/RowDropVolume.cs` and `.meta`: shared world-space geometry calculation.
- `Assets/_NeuroForge/Scenes/NeuroForge_Main.unity`: two carry settings and three Split padding settings saved.
- `Assets/_NeuroForge/Editor/RowDropValidation.cs` and `.meta`: explicit scoped application and isolated Editor checks; no automatic scene rebuilding.
- `Assets/_NeuroForge/Tests/Room03RowCarryPlayValidation.cs`: existing outside-area test now places its deliberately invalid release beyond the expanded boundary. This Play suite was **not run** in this task.
- This report, `Editor-Validation.json`, `Preservation.json` and `AGENTS.md`.

Cleaning padding is inherited from the new serialized field default on existing socket prefab instances. Save/reopen validation confirms its values. Both socket and Split padding remain editable in the Inspector.

## Verified

**20/20 Editor checks passed**, including after reopening the saved Main scene: five-sided extension and offset corners for all three recyclers and all three Split zones; rejection beyond/under the volumes; moved/rotated/non-uniformly scaled fixture; actual cleaning operation guards and drop-path progression; Split capacity rejection and reversible membership; both smaller carry settings; Training references; native keyboard/mouse enabled with no validation devices. Fixtures use an isolated temporary additive scene and independent dataset objects, without touching the live adventure.

Unity Console returned **zero error entries** after compilation and verification. Main is saved **outside Play Mode**, with no unsaved changes after validation.

Against user-saved baseline **65f88a5**, only five intended scene component blocks changed; **3,547 other scene blocks are unchanged**. Supplied models, UI images, official data, Training code, XR and project/package settings are unchanged. See `Preservation.json`.

These are geometry/data-rule/Editor checks. **Actual XRI carrying, release timing, readability and comfort are pending the user's hands-on test.** No final interaction regression, Android build or physical Quest test was performed.

## Your final test

1. Enter Play Mode, click the Game view, and reach the relevant mission through the normal flow. Use your existing simulator grip controls to pick up a **ROW handle**.
2. In Cleaning, verify that the tray and all its data shrink together. Release the currently valid whole row slightly in front of, behind, beside and above its recycler. Check compatible highlighting and a single successful removal.
3. Try a wrong row and a deliberately distant release. It should return safely at its original full size without changing the dataset. Individual cube missions should behave as before.
4. In Split, drop rows around all five expanded edges of Train/Test. Verify each docks once and counters stay correct. Retrieve a boxed row: it should become smaller while held. Return it to the tray or another box with available capacity.
5. A full box must still refuse extra rows. A release outside the accepted area must return to its previous home. Finish with **Split Data** as usual.
6. Training should retain its existing read-only rows, interactive headers and model workflow. Stop Play Mode when finished.

## Preservation

Baseline commit: **65f88a5** preserves the user's latest saved scene before this correction. The completed correction is committed separately.

External backup destination: `C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\Rows-1213-1323`. The backup script verifies source files by SHA-256, original model files, all existing APKs and a complete Git bundle. Its authoritative result is `Backup-Verification.json` in that destination; completion is reported only after the script succeeds.
