# Room 06 — Model Training implementation

**Implemented and integrated in the saved Main scene. Mathematical and static Editor checks pass. Final Play Mode interactions, readability/comfort and physical Quest checks remain pending with the user.** No Room 07 lesson, prediction room, NOVA/audio work, package upgrade or Android build was added.

## Implemented flow

1. Read the actual **AdventureDatasetState.TrainRows** after Data Split. The preparation tray clones the exact visual rows chosen for Train in Room 05, preserving IDs, displayed values, appearance and dimensions. The original records and physical rows are untouched. Preparation copies are read-only; users select column roles through the three styled headers rather than rebuilding or dismantling rows. Headers cycle **off → X input → y answer → off**, with teal X and purple y feedback. Only Hours=X, Absences=X and Result=y enables training. Row indices are not features.
2. **TRAIN** creates a real optimizer, invalidates obsolete saved state/visualization and runs bounded gradient steps over frames. The console shows actual sample count, two features, status, iteration/max, BCE and progress. Its compact curve contains actual measured BCE samples. The brain has a subtle light/emission pulse only while learning, then a steady low glow. Duplicate requests are rejected while busy.
3. The EDA-based scatter plot contains only actual Train records. Pass is green; Fail is red. Its purple line updates from intermediate learned parameters during optimization. The white background is generated only after TRAIN, and disappears on reset. After learning, select one real student point to inspect its original ID, values and target. Coincident points cycle IDs without coordinate jitter; no extra inspection quota is imposed.
4. **SAVE MODEL** becomes available after successful training and point inspection. It publishes the complete immutable model into the existing session state. Only then does Room 06 complete and **Door 06 → Model Evaluation** unlock. Repeated actions cannot increment completion. Room 07's interior remains its existing placeholder.

**RESET** cancels an active fit, clears model/curve/boundary/inspection state and keeps the same training records and column choices. A later TRAIN also invalidates the old model first. Changing header roles invalidates stale model state. Entering a later room does not retrain anything automatically.

## Real mathematics and persistence

`LogisticTraining` performs deterministic full-batch gradient descent from zero weights on two standardized training features. The means and population standard deviations come **only from TrainRows**; zero-variance scales safely fall back to 1. Targets remain the original binary Result values. The Test Set is never read by the production training or plot components, and is never used to calculate evaluation metrics here.

Default Inspector settings:

| Setting | Default |
|---|---:|
| Maximum iterations | 500 |
| Learning rate | 0.15 |
| L2 penalty | 0.01 |
| Convergence tolerance / patience | 1e-8 / 12 steps |
| Work per frame | At most 2 steps, with a 1ms budget checked between steps |
| Classification threshold | 0.5 |

The stable sigmoid uses separate positive/negative branches. BCE uses a log-sum-exp identity rather than `log(sigmoid)` at extreme values. The optimization objective is **BCE + 0.5 × L2 × squared normalized weights**, with an unregularized bias. The console and loss curve explicitly display **BCE**; the persisted model stores both BCE and the penalized final objective. Invalid numeric values/configuration, duplicate IDs and missing/invalid labels are rejected. Both classes must be represented. The C# solver implements the logistic-regression learning concept; numerical equivalence with scikit-learn is **not claimed**.

Iteration/progress values are measurements, not a timed animation. Early stopping retains the actual iteration count and fraction of the configured budget; it does not falsely display 500 iterations or 100% completion.

`TrainedLogisticModel` stores normalized weights/bias, raw-coordinate weights/bias, feature order (`StudyHours`, `Absences`), threshold, means/scales, training IDs/signature, optimizer settings, actual iterations, final BCE/objective, stop reason and trained status. `Probability(rawHours, rawAbsences)` applies the stored normalization; `Classify` uses the stored 0.5 threshold. These are inference APIs for later lessons, not a prediction/evaluation UI.

`AdventureDatasetState.TrainedModel` and `TrainingComplete` retain the model for the running adventure, consistent with the existing runtime Train/Test architecture. This is **session persistence**, not automatic reload across Play Mode restarts or application exits. An optional user-operated Editor command exports the saved model and its full-precision Train rows to JSON for inspection.

If a malformed/single-class Train Set is encountered, training is blocked. RESET explicitly reopens the existing Data Split workflow and leaves the return door open. Memberships and original cleaned records are retained; published split/model state is invalidated until the user corrects and confirms the split again. No record is automatically transferred, reshuffled or replaced. Ordinary training/reset does not change Train/Test assignments.

## Decision boundary

The curve is **a × hours + b × absences + c = 0**, corresponding to probability 0.5. Standardized weights are converted back to raw feature coordinates before plotting. The line is clipped to the Train-derived chart bounds; vertical, horizontal, near-zero and undefined/out-of-view cases are handled without fabricating a separator. The model is not forced to perfectly separate records. The optional equation is rounded for display only; all training/model values retain double precision.

Axes, shapes, font/material style and `EDAStudentPoint` record association are reused from Room 04. A dedicated training pointer keeps selection/progression independent from EDA. The selection surface is exactly in the points' plane to avoid parallax errors. No Test points, arbitrary example points, prediction labels or metrics are added.

## Actual assets

| Purpose | Original asset path |
|---|---|
| Console | `Assets/_NeuroForge/Models/Training-Control-Consol/Meshy_AI_Training_Control_Console_20261212_texture_fbx/Meshy_AI_Training_Control_Console_20261212_texture.fbx` |
| Console albedo | Same directory, `Meshy_AI_Training_Control_Console_20261212_texture.png` |
| Selected complete chamber | `Assets/_NeuroForge/Models/brain-in-a-jar/source/brain.fbx` |
| Inspected alternative jar | `Assets/_NeuroForge/Models/jar-brain/source/JARBRAIN.fbx` |
| Inspected separate brain | `Assets/_NeuroForge/Models/brain/source/BRAIN.fbx` |
| Reused row visual | `Assets/_NeuroForge/Prefabs/Laboratory/Room03TrayVisual.prefab`, via the actual Room 05 row objects |
| Reused tables | `Assets/_NeuroForge/Prefabs/Laboratory/Room02Table.prefab` |
| Step 1 illustration | `Assets/_NeuroForge/UI/Préparer les données d’entraînement ML.png` |
| Step 2 illustration | `Assets/_NeuroForge/UI/Étape 2 _ entraîner le modèle.png` |
| Step 3 illustration | `Assets/_NeuroForge/UI/Comprendre le modèle appris _ frontière décisionnelle.png` |

All three brain-related models were inspected. The complete chamber already contains the `cerveau` brain mesh, so adding another brain would duplicate it. Its room-local URP derivative corrects the Cylinder glass to transparent pale glass; original FBX/material/texture assets remain unchanged. One complete chamber is displayed on the original pedestal. Old placeholder brain, supports/rings and generic console controls are preserved inactive, not deleted. The existing chamber safety volume remains active.

The console is uniformly normalized to **1.45 × 0.8839 × 1.3239m**, retaining all **226,988 triangles**. The complete chamber uses uniform width **0.75m** and retains its **65,484 triangles**. Original textures/UVs are retained. No mesh simplification, generated replacement model, downloaded art or new dependency was introduced. Quest performance is unprofiled; no 72 FPS claim is made.

Derived prefabs: `Assets/_NeuroForge/Prefabs/Training/TrainingConsole.prefab` and `TrainingBrainChamber.prefab`. Room-local URP materials are under `Assets/_NeuroForge/Materials/Training/`; the console references its original PNG directly. The brain's original color materials are retained through derivatives, and the glass conversion is local to this room.

All supplied illustrations use unlit white-tinted UI/Default, original aspect ratios, no crop/frame and no recreated educational TMP paragraphs. North images sit slightly in front of the existing decorative rail. All architectural wall materials and global lighting settings remain unchanged. The exact original **LiberationSans SDF / LiberationSans SDF - Drop Shadow** assets are reused, including UNDERLAY_ON.

The console's printed network diagram, fake epoch values and fake loss are covered by a locally aligned opaque rounded display. Original texture bytes are unchanged. The live screen does not depict logistic regression as a multilayer neural network. Original-asset preview images under `AssetInspection` are inspection evidence, not live training results.

## Scene hierarchy and physical mappings

Under **NeuroForge Laboratory / Seven Rooms / Room 06 - MODEL TRAINING / Model Training Experience**:

- **Step 1 - Prepare Train Set / Reused Data Tray - Train rows only**: the source frame and three selectable header canvases. Runtime rows are exact read-only visual copies of selected Train rows.
- **Step 2 - Real model training / Training console (move this root)**: original textured console, base/screen/side collision volumes, three invisible physical controls and **Real training display overlay**. Table and control positions are local/editable.
- **Single complete brain chamber**: selected original jar/brain, one subtle light and `TrainingBrainPulse`.
- **Step 3 - Actual training decision boundary**: reused visualization table, editable chart origin, dynamic selected-record panel and equation. No second decorative machine was invented.
- Three supplied illustration canvases, plus the existing Room 06 badge repositioned on the east wall.

| Physical imported control | Action | Measured local surface centre | Normal |
|---|---|---|---|
| Large orange centre TRAIN | Validate preparation and start actual learning | (0, 0.255, -0.65068) | (0.00013, 0.55158, -0.83412) |
| Left circular RESET arrow | Cancel/reset; explicit split correction when invalid | (-0.215, 0.255, -0.56601) | (0.00211, 0.54935, -0.83559) |
| Right SAVE MODEL disk | Persist the trained/inspected model and complete | (0.205, 0.255, -0.56601) | (0.00616, 0.54336, -0.83948) |

Zones use the measured surface orientation plus 12mm normal clearance. TRAIN is 0.19 × 0.14m; RESET/SAVE are 0.13 × 0.10m. World-space Button Images and every interaction color state have alpha zero; there is no button text or visible primitive. Environment-layer occlusion remains enabled. The measured display surface and all normals are recorded in `Console-Surfaces.json`. The overlay is offset locally to clear the curved printed screen; it follows the console root rather than becoming a separate dashboard.

No mandatory Inspector configuration remains. Important references/settings are assigned and exposed on the new components. Do not rerun **Room06Authoring.Apply** over authored edits; its guard refuses an already integrated training room.

## Created and modified files

New runtime scripts under `Assets/_NeuroForge/Scripts/Environment/`:

- `LogisticTraining.cs`: settings, validation, optimizer, immutable model and boundary clipping.
- `ModelTrainingExperience.cs`: dataset access, frame-budgeted execution, reset/save and progression.
- `TrainingPreparation.cs`: exact Train-row visual reuse and X/y role selection.
- `TrainingControl.cs`: physical-control/header UI bindings.
- `TrainingConsoleDisplay.cs`: real counters/BCE/progress and measured loss curve, bounded to at most 256 retained samples.
- `TrainingBrainPulse.cs`: subtle local emission/light behavior.
- `TrainingDecisionPlot.cs`, `TrainingPlotPointer.cs`: actual training scatter, learned line and point inspection.

New Editor scripts: `Assets/_NeuroForge/Editor/Room06Assets.cs`, `Room06Authoring.cs`, `Room06Validation.cs`. All scripts and derived assets have visible `.meta` files.

Shared changes: `AdventureDatasetState.cs` adds model publication/invalidation/completion and explicit split reopening. `DataSplitAssignment.cs` and `DataSplitExperience.cs` add the explicit correction route while retaining existing normal splitting behavior. No original row-carry or XR/input code is changed in this task.

Scene: `Assets/_NeuroForge/Scenes/NeuroForge_Main.unity`. Additional changes are the three illustrations' aspect-preserving import metadata, new Training prefabs/materials and this documentation. Original PNG/FBX/texture bytes are unchanged. Baseline **b734f4f** preserves the supplied assets and pre-existing authored Main before implementation.

## Verification and limits

| Verification | Result |
|---|---|
| Pure mathematics / isolated session fixtures | **35/35 PASS**, `Mathematics.json` |
| All possible manual 3-record held-out choices | **288 optimizer fixtures**: 120 mean, 84 median, 84 drop; Train sizes 7/6 |
| Saved-scene references, button invisibility/occlusion, fonts, images, glass chamber, white walls, input cleanup | **13/13 PASS**, `Static.json` |
| Source/other-room preservation | **PASS**, `Preservation.json` |
| Compilation / missing scripts | **No new errors / 0 missing scripts** |
| Final Play Mode flow, actual controller clicks, brain pulse and live curve visuals | **Pending with user** |
| Previous-room Play Mode regressions | **Not rerun; user manual review pending** |
| Physical Quest, stereo comfort/reach/performance, Android build | **Deferred / not run** |

Math checks cover stable extreme logits/BCE, real objective reduction, Train-only normalization, precise fractional data, raw-space coefficient conversion, deterministic gradients, constant features, early stopping, invalid labels/IDs/numbers/configuration, vertical/horizontal/undefined clipping, model/session persistence, one-time completion and explicit correction without automatic transfers. Test fixtures are isolated and do not replace or train the user's live session. No Test predictions or evaluation metrics are calculated.

The static check verifies native keyboard/mouse enabled and no leftover validation devices. No synthetic input devices or automatic final interaction suite were created. Editor screenshots show the initial waiting state, not a fabricated trained model. Source/source-asset inspection and mathematical checks are clearly separate from actual Play/headset validation.

Preservation comparison confirms **3,132 existing serialized blocks outside Room 06** and all **four global scene settings** are unchanged from baseline. Original models, data, materials, prefabs, XR/package/project settings have no content edits. Only the explicitly listed shared C# recovery/model APIs and supplied illustration import metadata change outside the new room-local assets.

**Interpretations:** the preparation rows are read-only exact visual copies, with column headers as the interactive selection mechanism; no original row is physically separated. The existing EDA visualization components are reused on a table rather than adding a second full machine. Persistence follows the existing in-memory adventure session; the optional JSON export is user-operated evidence, not an automatic resume system. Room 08 is mentioned only as a future model consumer; no room or prediction activity was built.

Main is saved outside Play Mode. The verified external source/history/historical-APK backup is **C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\R06-1213**; its `Backup-Verification.json` records the exact final commit and SHA-256 checks. Existing APKs are historical and do not contain Room 06. Stop after Room 06; await explicit approval before Room 07.
