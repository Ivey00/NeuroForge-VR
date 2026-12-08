# NeuroForge VR

Educational VR Machine Learning laboratory guided by NOVA, for beginners and younger audiences. Independent from OrbitGuard: never reuse its repository or modify other projects.

Target: Meta Quest 2, Unity 2022.3.62f2, URP, OpenXR, XR Interaction Toolkit and Input System. Do not upgrade Unity or add competing XR frameworks/full Meta SDK without a concrete requirement. Target 72 FPS; only headset profiling can establish performance.

Workflow: welcome/tutorial, data import, cleaning/preprocessing, EDA, stratified train/test split (30%, seed 42), logistic regression (max_iter=500), prediction/evaluation including recall and classification report. Use sklearn breast cancer dataset in later phases. Educational only, never medical diagnosis; label simulated missing values and duplicates.

Art: colorful, playful, scientific cartoon laboratory; avoid dark navy environments, monotonous panels and industrial realism.

Phase 02 is explicitly approved: construct seven connected laboratory rooms, adapted asset prefabs, bold readable UX, prepared interaction stations and Editor-only all-room preview. Preserve validated Phase 01 XR locomotion/safety and XRTest. Stop before Phase 03, ML/preprocessing algorithms, full missions, NOVA dialogue and final audio. Keep architecture simple, original content in Assets/_NeuroForge and vendors separate.

Preservation: maintain visible .meta files and text serialization; commit a baseline before major changes and validated work afterward. Never delete project content casually. Make timestamped source backups outside the project, verify integrity and document exact locations. Never publish remotely without explicit permission.

Validate every phase with automated, Editor and physical headset results clearly separated. Never claim unperformed checks passed. Save scenes/settings, leave Play Mode off, record remaining blockers and manual steps in Documentation.


Current validation policy: Unity Editor/XR Device Simulator is the primary environment. Quest 2 is unavailable; do not request connection, ADB deployment or physical tests until the user explicitly confirms availability. Preserve Quest controller settings and diagnostics. Physical validation is deferred and does not block technical readiness for Phase 02 scene construction. Phase 02 is approved; Phase 03 requires explicit approval.

Phase 02 desktop construction is complete: saved Main has seven furnished rooms and Editor-only F8 preview. Main Play 29/29, furnished circulation 23/23, static 14/14 and Phase 01 regression 79/79 pass. Refer to Documentation/Phase02/Phase02-Report.md. Await user visual and technical approval before Phase 03. Do not rerun destructive scene builders over authored work; use explicit scene saves and reopen verification for tool-driven edits.

Desktop input correction: interrupted validation previously left native keyboard/mouse disabled behind orphaned virtual devices. Validation teardown and Editor recovery now handle early stop/reload/Play transitions. Always verify native keyboard/mouse enabled and no validation devices remain after automated suites; synthetic input passes alone do not establish ordinary user input. Native Windows movement/look and six cleanup/recovery checks are recorded in Documentation/Phase02/Input-Recovery-Validation.json.

