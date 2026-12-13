# Room 07 — Model Evaluation

**Implemented in the saved Main scene.** The supplied four-button console evaluates the actual saved Room 06 model on the user's actual Room 05 Test Set. Three supplied-style cards show selected metrics, the confusion matrix and both classification-report rows. Exploring all four metrics reveals the existing trophy.

## 1. Supplied assets and appearance

- Machine: `Assets/_NeuroForge/Models/evaluation-machine/Meshy_AI_Data_Explorer_Console_20261213_texture_fbx/Meshy_AI_Data_Explorer_Console_20261213_texture.fbx`, with its original adjacent color texture. Original FBX, texture maps, ZIP and metadata are preserved.
- Card: `Assets/_NeuroForge/UI/metric-card.png`, reused three times with original transparent edges and aspect ratio. Rounded local color-matched patches hide the baked “Metric Name”, dashes and description, retaining the target icon and decorative frame. No replacement illustration/background was generated.
- Poster: `Assets/_NeuroForge/UI/evalution.png`, original full image, white/unlit `UI/Default`, no cropping, stretching or extra frame. Only new PNG import metadata was adjusted for resolution, aspect and transparency.
- Existing table, podium, trophy, Room 07 badge, architecture and inbound Door 06 are reused. Generic old monitor panels/labels are inactive, not deleted. Original room walls remain pure white.
- Exact typography: `Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset` and `LiberationSans SDF - Drop Shadow.mat`, bold, shared preset unchanged.
- URP derivative: `Assets/_NeuroForge/Materials/Evaluation/EvaluationConsole-0.mat` retains the original source albedo; `Assets/_NeuroForge/Prefabs/Evaluation/EvaluationConsole.prefab` preserves the original mesh. No package or Unity changes.

Asset front/back previews and measured size/174,434 triangles are in `AssetInspection`. Final console size is approximately **1.00 × 0.911 × 0.607 m**. Headset profiling has not been performed.

## 2. Code and responsibilities

New runtime scripts, each with Unity metadata, under `Assets/_NeuroForge/Scripts/Environment/`:

- `ModelEvaluation.cs`: immutable per-record prediction result; Test validation; existing model inference; confusion counts and metric formulas.
- `ModelEvaluationExperience.cs`: one cached evaluation per observed model/Test collection, recovery state, four unique metric visits and trophy/future transition.
- `EvaluationMetricControl.cs`: physical-cap invisible UI event mapping.
- `EvaluationCards.cs`: dynamic selected metric, count grid, classification values and short operational status.

Modified `AdventureDatasetState.cs`: stores `Evaluation`, `EvaluationComplete`, `PredictionUnlocked`, publication validation and a one-time `onEvaluationCompleted` event. Existing training invalidation/new model publication clears evaluation. No training algorithm or earlier-room data logic was changed.

New Editor scripts: `Room07Assets.cs` (geometry/texture preview and local URP adaptation), `Room07Authoring.cs` (guarded one-time integration), `Room07Validation.cs` (metrics, session/UI-event fixtures and static scene checks). **Do not rerun the authoring builder over later manual scene edits.**

## 3. Saved hierarchy and layout

Root: `NeuroForge Laboratory/Seven Rooms/Room 07 - EVALUATION/Model Evaluation Experience`.

Children, in room-local metres:

- `Evaluation console - move this root`: **(−0.25, 0.93, 1.90)**, on the unchanged worktop.
- `Selected metric card`: **(−2.00, 2.25, 3.04)**, width **1.70 m**.
- `Confusion matrix card`: **(−0.15, 2.40, 3.04)**, width **1.80 m**; raised above the console so counts are visible.
- `Classification report card`: **(1.95, 2.25, 3.04)**, width **2.20 m**; wider to fit five columns.
- `Supplied evaluation illustration`: **(0, 1.65, −3.06)**, yaw **180°**, width **3.90 m**, on the facing wall with an unobstructed view.

The existing badge is relocated to the west wall at **(−3.11, 2.55, 1.20), yaw −90°**, preserving its authored scale. The trophy and podium keep their original positions. The trophy visual is hidden until evaluation completion; its original components are retained.

`Station.png` / `Illustration.png` show the saved waiting-state Editor scene. `Cards-Fixture.png` and `Fixture-Results.json` use an **independent test session**; their example numbers are not the user's adventure results.

## 4. Physical controls and Inspector settings

Under the console root, four Canvas children map left to right:

| Physical cap | Child | Action |
|---|---|---|
| Blue | `Invisible Accuracy button` | Accuracy |
| Purple | `Invisible Precision button` | Precision |
| Green | `Invisible Recall button` | Recall |
| Orange | `Invisible F1 button` | F1-score |

Positions are measured by mesh raycasts and source-texture color sampling, not guessed from bounding boxes. Exact surface coordinates, normals and sample counts are in `Button-Surfaces.json`. Each child sits **0.012 m along its measured normal**, with rotation `LookRotation(-normal, up)`, scale **0.001**, RectTransform size **170 × 135** (0.170 × 0.135 m).

Each has `Image.color.a = 0`, raycast enabled, `Button.transition = None`, all five state-color alphas zero, keyboard navigation disabled, `TrackedDeviceGraphicRaycaster` and its assigned `EvaluationMetricControl`. Small operational labels sit separately below the caps. No extra visible Unity button is present. Environment colliders leave the control surfaces clear; actual centre rays pass.

`Dynamic evaluation readout` uses the existing lower front plate, leaving the decorative main machine screen intact. Controls stay disabled until a saved model and valid Test Set are available.

## 5. Actual inference and calculations

The controller reads `AdventureDatasetState.TrainedModel` only after `TrainingComplete`, and **only `TestRows`**. It validates nonempty rows, finite inputs, binary actual labels, unique IDs, supported stored feature order and no overlap with training record IDs. It never reloads Excel, recreates removed rows, substitutes Train data or retrains.

For each actual held-out record it calls the saved model's `Probability(StudyHours, Absences)` once, retaining the original record, probability, actual class and prediction at the stored threshold. The saved means/scales and feature order are reused. Model parameters and Train/Test memberships/order stay unchanged.

Counts: **TP** actual/predicted Pass, **TN** actual/predicted Fail, **FP** actual Fail/predicted Pass, **FN** actual Pass/predicted Fail. Pass is positive.

- Accuracy = `(TP+TN)/N`.
- Precision = `TP/(TP+FP)`.
- Recall = `TP/(TP+FN)`.
- F1 = `2*TP/(2*TP+FP+FN)`, the equivalent count form, including zero F1 when all positives are missed.

Undefined selected-card denominators display **N/A** with a reason. Classification rows use **zero_division=0** consistently. All displayed ratios are one-decimal percentages; support stays integer. Both class rows are independently calculated one-versus-rest. Matrix orientation is rows **Actual Fail/Pass**, columns **Predicted Fail/Pass**, so cells are **TN FP / FN TP**. Correct cells are green, errors coral/red. Total matrix count and combined support equal the actual Test count.

Selecting a button updates only the first card and machine status; matrix/report values and cached predictions stay unchanged. Default Accuracy is displayed without counting as an explored button. A new saved model or Test collection invalidates the cache and exploration.

## 6. Progression, recovery and scope

The four distinct button actions are tracked as a bit mask; repeated clicks do not inflate progress. Completion requires a successful evaluation and all four unique selections, without a score threshold. Completion reveals the existing trophy, retains the model/results, sets `PredictionUnlocked` and fires the session event plus `onPredictionUnlocked` on the room controller.

Missing model/Test data shows a waiting explanation and disabled controls. An invalid-data preview visit inside Room 07 opens the existing Door 06 return route to Training; no fake results are produced.

**There is no Room 08 or outgoing door in the existing seven-room scene.** No room or doorway was invented. `predictionDoor` is intentionally unassigned; the future Prediction transition can bind the existing `PredictionUnlocked` state/event or assign a future `LabDoor`. This is the only remaining transition integration dependency. Room 08, NOVA, audio, Android deployment and extra packages are out of scope.

## 7. Verification and limitations

**29/29 Room 07 checks pass**, covering perfect/wrong/mixed predictions; both report rows; N/A/zero conventions; single-class/empty/invalid sets; all three real cleaning paths; actual model inference and threshold; no Train leakage; exact font/artwork; four invisible controls and unobstructed centre rays; Button event-to-card mapping; stable cached result and other cards; one-time trophy progression; model replacement/reset invalidation; and unchanged live/native input.

The existing Room 06 mathematical/session regression suite also passes **35/35**. Its static suite returns **12/13**: the old fixed-position badge assertion expects `(3.11, 2.55, -1.85)`, while the user's baseline already places it at approximately `(−0.188, 2.617, −3.192)`. The badge block is byte-for-byte unchanged by Room 07. The current result is preserved in `Room06-Static-Regression.json`; the old historical report was retained. No user layout was moved back to satisfy that stale assertion.

Final compilation/Console check: **zero errors**. One existing XR Manager `StopSubsystems without an initialized manager` warning remains; no XR settings were altered. Main is saved/reopened outside Play Mode, native keyboard/mouse enabled, no validation devices.

**Pending:** user's final interactive simulator/controller tests, visual/reach/readability approval and actual Quest comfort/performance validation. The UI fixtures exercise real Button events but do not claim physical ray clicks or headset testing. Existing APKs are historical; no evaluation APK was built.

The supplied poster itself uses illustrative scores and a simplified “Prediction / Recall / Report” drawing; it does not contain every metric/CM definition listed in the brief. It is preserved unchanged. The live cards provide actual Accuracy and confusion results; poster numbers never enter runtime calculations.

## 8. Preservation and delivery

Baseline commit **acec5b5** preserves all new supplied sources and the user's latest scene edits. **3,336 existing scene blocks outside Room 07** are unchanged; the sole intentional shared-state component change adds an empty completion event. Global scene settings, original models/data, Training algorithm, wall material, XR and package/project settings are preserved (`Preservation.json`). Only the two new PNG import metadata files changed in the source UI assets.

No mandatory Inspector setup remains for Room 07. User adjustments can be made on the named console root, card RectTransforms or the four named control zones, without rerunning builders.

External verified source/Git/APK backup destination: `C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\R07-1213-1535`. Completion and hashes are recorded by `Backup-Verification.json` in that destination. No remote publication.
