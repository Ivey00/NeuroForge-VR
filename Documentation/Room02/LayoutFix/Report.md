# Room 02 — authored layout and paper feed correction

**11 December 2026. Desktop automated validation: PASS. Human interaction/visual review: pending. Physical Quest validation: deferred.**

The user's paper, holder and box transforms were saved before implementation in baseline commit **f61fdc1**. The exact local poses are recorded in `Authored-Poses.txt`. Reopening the repaired Main scene confirms all nine position/rotation/scale comparisons pass. The readable paper remains at its authored **3.1791 scale**, and the box keeps its authored facing direction.

## Changes

- Recovery captures the authored paper pose and size, with an anchor relative to the holder. Moving, rotating or scaling the holder during play carries its docked paper/home with it. The visual image determines the paper collider size.
- The socket, feed pose, slot outline and collision frame now belong to the box and follow its transform. Stale world-space collider proxies remain preserved but inactive. Holder colliders follow the stand; only the sheet ignores its own stand colliders.
- Release acceptance uses the paper's nearest surface/edge near the opening rather than requiring its root pivot inside a small fixed target. A held sheet, another object or a slot obscured by other solid geometry cannot import. The box's own geometry no longer incorrectly blocks visibility of its opening.
- After release, the enlarged sheet aligns and temporarily reduces to fit the actual slot width, feeds completely below the opening, then disappears. The collider is disabled only during consumption. Its readable/resting/held size is preserved before import. Import publishes the existing dataset exactly once and unlocks only the existing next door.
- `NeuroForge > Room 02 > Fit anchors to authored paper and machine` can refit geometry/anchors after further Edit Mode layout edits. Save first; use outside Play Mode. It preserves the three authored root transforms and does not rebuild the room.

## Evidence

- **33/33 Room 02 Play checks:** real XRI direct/ray selection; release lifecycle; recovery pose/scale; holder transform following; box-relative frame; full-size bottom-edge release with 25° yaw; fitted width and final upper edge below mouth; once-only import, exact DataFrame, progression, keyboard movement, snap turn, teleport and table collision. Fixtures and synthetic input are automated Editor evidence, not a human usability test. See `../Play-Validation.json`.
- **23/23 collision/circulation checks:** actual CharacterController movement, doors, exterior boundaries and missing scripts. See `Circulation-Validation.json`.
- **9/9 saved transform comparisons:** `Saved-Pose-Validation.json`.
- **37/37 Welcome regression checks:** `Welcome-Regression.json`.
- **1,396 protected scene blocks unchanged:** Welcome and Rooms 03–07, compared with baseline; see `Other-Room-Preservation.json`.
- Saved screenshot: `../Screenshots/Layout-Preserved.png`. Original models, textures, materials, metadata, dataset and XR configuration were preserved. No package changes or Android rebuild were required.

## Manual review

Open Main, Play, click Game and complete Welcome. In Data Import, grab the larger sheet and drop it away from the stand; it should recover to the edited pose and size. Grab again, bring its lower edge near the outlined top slot and release **G** before releasing **Space**. It should feed fully inside, show the DataFrame and unlock Cleaning. Confirm the motion looks natural from your preferred viewing position. Existing desktop controls are in `../Manual-Validation.md`.

Human release/reach/visual comfort review remains pending. Quest testing and 72 FPS profiling remain deferred until hardware is available. Existing APKs are preserved historical artifacts and do not contain this correction.

Final Editor verification: Main reopened, saved and outside Play Mode; zero missing scripts; native keyboard/mouse enabled; no validation devices remain. Console has no errors and retains the existing uninitialized XR manager shutdown warning. See `Final-Editor-State.json`.

## Preservation

Pre-fix verified source/APK/Git backup: `C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\R02layout-pre-20261211` (baseline f61fdc1; 2,448 source files, 1,264 original model files, four APKs).

Final verified source/APK/Git backup: `C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\R02layout-20261211`. Its `Backup-Verification.json` records the final commit and SHA-256 checks; `Git-Bundle-Verification.txt` records repository bundle validation.
