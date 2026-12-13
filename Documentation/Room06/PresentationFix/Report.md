# Training room presentation correction — 13 December 2026

**Implemented:** remove the large yellow streaks, make training visible in the brain, and relocate the purple preparation tray beside its illustration on the wall facing the console.

## What changed

**Loss graph.** The old `LineRenderer` used width **2.5 world metres**, even though its point coordinates were on a Canvas scaled to 0.001. The yellow objects were oversized loss-curve ribbons. That renderer is now disabled. A dedicated `TrainingLossGraphic` draws the same real BCE samples as **2.5-pixel Canvas geometry**, with the correct screen draw order. It cannot produce world-sized ribbons, does not intercept clicks, and clears on RESET. The old renderer reference is retained for existing validation/tooling compatibility; shared materials are unchanged.

`Loss-Fixture.png` shows the actual rendered correction using an **independent six-record Editor optimizer fixture**, not the user's live training session. It verifies visible curve placement; it is not a completed user mission or a physical-headset result.

**Brain.** The existing `cerveau` mesh gently breathes (±4.5%), sways (up to 6°) and bobs (±1.2 cm), with smooth purple emission and a soft local light. The existing real `experience.Busy` flag drives the motion, with a short blend in/out. There is no fake training delay, new particle effect, extra brain or animation of the jar/supports. The animation compensates for the imported mesh's off-centre pivot. After learning, the brain settles at its original pose with a steady low glow. Disabling restores the original transform and material property block.

**Preparation tray.** The existing complete frame, column controls and safety backing now sit at room-local **(−1.30, 0, −2.81), yaw 180°**, beside the existing Step 1 preparation illustration on the wall facing the console. All supplied posters retain the user's current positions, dimensions and scales. `Preparation.png` is an Editor preview; rows appear through normal adventure progression at runtime.

## Validation

- **13/13 targeted Editor checks pass:** screen-graphic configuration; relocated tray orientation and gap beside the poster; real BCE points inside the chart; RESET cleanup; 48 animation phases demonstrating visible motion; brain remaining inside the glass; stationary jar/supports; bounded lighting; steady learned state; exact disable restoration; unchanged live Train/Test/model references; native input and Play state.
- **13/13 existing Room 06 static integration checks pass** after reopening Main, including required references, three physical buttons, header controls, typography, supplied illustrations and collision-ray clearance.
- Unity Console returned **zero error entries** after final compilation/validation. Main was saved and reopened with **Play Mode off** and **no unsaved changes**. Native keyboard/mouse remain enabled; no validation input devices were created.
- Fixtures ran in a temporary additive Editor scene. The optimizer, real Train-only data pipeline, loss calculations, model publication and door progression are unchanged. No user session was trained/reset by the checks.
- Final interactive Play/controller/readability/comfort review remains **pending the user**. No physical Quest tests, Android build or performance claim.

## Preservation and files

Baseline **4e44757** preserves the user's latest saved scene, including authored poster and plant adjustments, before this correction. No room builder was rerun.

Changed runtime files:

- `Assets/_NeuroForge/Scripts/Environment/TrainingConsoleDisplay.cs`
- `Assets/_NeuroForge/Scripts/Environment/TrainingBrainPulse.cs`
- New `Assets/_NeuroForge/Scripts/Environment/TrainingLossGraphic.cs` and `.meta`

Other delivery files:

- `Assets/_NeuroForge/Scenes/NeuroForge_Main.unity`: frame relocation, pulse parameters, screen-graphic reference/child and disabled legacy renderer.
- New `Assets/_NeuroForge/Editor/Room06PresentationFix.cs` and `.meta`: explicit scoped authoring, isolated fixtures and captures. Do not rerun over later authored edits.
- This report, `Editor-Validation.json`, `Preservation.json`, `Loss-Fixture.png`, `Preparation.png`, and the workflow note in `AGENTS.md`.

Only **five existing scene blocks** changed; **3,547 existing blocks** are unchanged, and four blocks add the single Canvas curve object. Original models, posters, fonts, materials, dataset assets, other-room code, XR configuration, package settings and project settings are unchanged.

External backup: `C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\R06Fix-1213-1407`. The backup script checks source-file SHA-256 hashes, original model files, the Git bundle and existing APKs. `Backup-Verification.json` in that destination records completion.

## Your final review

1. Follow the normal flow into Training. Verify the purple row tray and its selectable headers are now beside the preparation illustration. Select hours/absences as X and result as y.
2. Press **TRAIN**. The small yellow loss curve should stay within the console screen. No large yellow streaks should cross the room.
3. While the actual iterations run, look at the brain: it should gently move and brighten inside the stationary jar. It settles when training ends. No artificial delay was added, so animation lasts only as long as real training.
4. Inspect a plot point and **SAVE MODEL** as usual. Test RESET/retraining if desired; the curve and motion should reset and restart cleanly.
5. Leave Play Mode off after testing. No Room 07 implementation is included.
