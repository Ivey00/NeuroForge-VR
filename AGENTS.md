# NeuroForge VR

Educational VR Machine Learning laboratory guided by NOVA, for beginners and younger audiences. Independent from OrbitGuard: never reuse its repository or modify other projects.

Target: Meta Quest 2, Unity 2022.3.62f2, URP, OpenXR, XR Interaction Toolkit and Input System. Do not upgrade Unity or add competing XR frameworks/full Meta SDK without a concrete requirement. Target 72 FPS; only headset profiling can establish performance.

Workflow: welcome/tutorial, data import, cleaning/preprocessing, EDA, stratified train/test split (30%, seed 42), logistic regression (max_iter=500), prediction/evaluation including recall and classification report. Use the user's official Student Pass/Fail dataset, stored in Assets/_NeuroForge/Data/student_results.csv and StudentResults.asset, with its exact 10 ordered rows. Educational only; label any later simulated missing values and duplicates.

Art: colorful, playful, scientific cartoon laboratory; avoid dark navy environments, monotonous panels and industrial realism.

Phase 02 is explicitly approved: construct seven connected laboratory rooms, adapted asset prefabs, bold readable UX, prepared interaction stations and Editor-only all-room preview. Preserve validated Phase 01 XR locomotion/safety and XRTest. Stop before Phase 03, ML/preprocessing algorithms, full missions, NOVA dialogue and final audio. Keep architecture simple, original content in Assets/_NeuroForge and vendors separate.

Preservation: maintain visible .meta files and text serialization; commit a baseline before major changes and validated work afterward. Never delete project content casually. Make timestamped source backups outside the project, verify integrity and document exact locations. Never publish remotely without explicit permission.

Validate every phase with automated, Editor and physical headset results clearly separated. Never claim unperformed checks passed. Save scenes/settings, leave Play Mode off, record remaining blockers and manual steps in Documentation.


Current validation policy: Unity Editor/XR Device Simulator is the primary environment. Quest 2 is unavailable; do not request connection, ADB deployment or physical tests until the user explicitly confirms availability. Preserve Quest controller settings and diagnostics. Physical validation is deferred and does not block technical readiness for Phase 02 scene construction. Phase 02 is approved; Phase 03 requires explicit approval.

Phase 02 desktop construction is complete: saved Main has seven furnished rooms and Editor-only F8 preview. Main Play 29/29, furnished circulation 23/23, static 14/14 and Phase 01 regression 79/79 pass. Refer to Documentation/Phase02/Phase02-Report.md. Await user visual and technical approval before Phase 03. Do not rerun destructive scene builders over authored work; use explicit scene saves and reopen verification for tool-driven edits.

Desktop input correction: interrupted validation previously left native keyboard/mouse disabled behind orphaned virtual devices. Validation teardown and Editor recovery now handle early stop/reload/Play transitions. Always verify native keyboard/mouse enabled and no validation devices remain after automated suites; synthetic input passes alone do not establish ordinary user input. Native Windows movement/look and six cleanup/recovery checks are recorded in Documentation/Phase02/Input-Recovery-Validation.json.

Explicit new scope: finalize Welcome only and its existing transition to Data Import, including supplied artwork/voice, timed NOVA introduction, subtitles, skip/replay and one-time Welcome completion unlocking only Door 01. This authorizes that limited introduction/progression work despite the earlier Phase 03 stop. Other educational rooms/missions remain out of scope. Keep automatic all-room preview off during the Welcome experience. Stop for visual/functional approval before modifying Room 02.

Welcome desktop gate: 37 Play checks, 16 static checks, 23 circulation checks and 79 Phase 01 regressions pass. Supplied assets/metadata and Rooms 02-07 are preserved. See Documentation/Welcome/Welcome-Report.md and Manual-Validation.md. The 37.64s supplied voice has 22 timed subtitle cues; optional SFX fields remain empty. Human visual/audio approval is pending; physical Quest remains unavailable. Leave Main saved outside Play Mode and wait before modifying Room 02.

Room 02 Data Import is explicitly authorized. Modify only Room 02 and its progression to Room 03; preserve Welcome and other room interiors. Use the supplied custom table, import box, sheet holder/image and existing furniture packs. The user's official Student Pass/Fail dataset (student_results.xlsx, 10 ordered rows, 2 features, 1 target, 6 pass/4 fail) supersedes the earlier breast-cancer dataset plan for the adventure. Simulate read_excel inside Unity, with reusable structured data and one educational import action. No Python runtime/backend, package upgrades or headset deployment. Keep all original assets and exact dataset values; stop after Room 02 validation.

Room 02 desktop gate: 27 interaction/recovery/data/progression tests, 37 Welcome regressions, 23 circulation checks and 12 static checks pass. See Documentation/Room02/Report.md. Original dataset values remain fixed; AdventureDatasetState publishes the read-only rows to later rooms. Optional insertion/success sounds are unassigned. Human headset/readability/reach review is deferred. Stop after Room 02; do not implement Cleaning or later missions without approval.

