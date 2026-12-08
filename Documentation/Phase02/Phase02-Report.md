# **Phase 02 — Laboratory construction report**

**Date: 8 December 2026. Desktop construction gate: PASS.** The saved **NeuroForge_Main** contains seven connected, furnished rooms, the validated XR player and an Editor-only all-room preview. **Visual approval remains with the user. Phase 03 is not authorized.**

**145/145 final desktop checks pass**, comprising 66 Main-scene checks and 79 Phase 01 regression checks. The earlier 23-check blockout report is retained separately.

**Post-delivery correction:** the user's normal Play session revealed that an interrupted validation run had left native keyboard/mouse devices disabled and its temporary devices active. The earlier synthetic checks passed but did not establish native input restoration. The Editor test infrastructure now restores input on teardown, assembly reload and Play transitions. Native Windows input was separately verified in ordinary Play without a test runner: approximately **1.0 m** body movement and **16.2°** head rotation. See [input recovery evidence](Input-Recovery-Validation.json). This was OS-injected desktop input, not physical Quest testing. **The user then explicitly confirmed: “Walking and looking work.”** This confirms desktop walking and mouse look only; other manual visual/accessibility checks remain pending. The player, Quest bindings, original assets and lab scene were unchanged by this correction.

The **29/29 Main checks were rerun successfully**, followed by explicit verification that the real devices were enabled and temporary devices absent. **Six additional input-recovery checks pass**, covering normal completion, early stopping of both suites, legacy orphan recovery and the ordinary native input path. The correction is preserved in a separate external snapshot: **C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\P02input-20261208**. Its **Backup-Verification.json** identifies the exact correction commit and per-file hashes; the earlier Phase 02 snapshot is retained.

| Validation | Status | Evidence |
|---|---|---|
| Desktop laboratory | **PASS** | 29 Main Play Mode checks; 23 furnished circulation/collision checks; 14 static checks. |
| Phase 01 regression | **PASS** | 32 desktop input + 17 geometry + 30 safety/interaction checks; **79/79**. |
| Android build | **Previous Phase 01 PASS; Phase 02 NOT RUN** | All four existing APKs preserved. This task did not build or deploy a laboratory APK. |
| Physical Quest | **DEFERRED** | Headset unavailable by user instruction. No ADB, physical test, comfort or 72 FPS claim. |
| User visual/accessibility review | **PENDING** | Room screenshots and manual checklist supplied. |

## **Delivered environment**

The compact U-shaped route is **Welcome → Import → Cleaning → EDA → Split → Training → Evaluation**. Each room is 6.6 m square, connected through a 2.05 m doorway. Cream surfaces, mint/violet/orange/yellow/sky accents, rounded posts, plants, floor arrows and room numbers establish a friendly science laboratory. Destination signs identify the correct room from each side of a doorway.

- **Welcome:** imported reception desk, friendly NOVA, bold title, seven colored/numbered adventure stages and future Start Adventure location.
- **Import:** recovered-texture cartridge and reader, tabletop tray, real XRI socket and **INSERT CARTRIDGE / CARTRIDGE READY** feedback. Both direct and ray grabbing work; socket insertion/removal passes. No dataset is loaded.
- **Cleaning:** imported scanner, open recycler with separate wall/bottom colliders, three configurable grabbable **NaN / 7.2 / 12** blocks, clean-data tray and explicit practice-data label.
- **EDA:** imported table beside the circulation path, individually editable bars and scatter points, **DEMO DATA** legend and separate statistics placeholder. No chart is baked into a texture or mesh.
- **Split:** imported sorter, separate insertion tray, ramps, open **TRAIN 70% / TEST 30%** bins, grabbable A/B blocks, counter locations and future Start Split control. No splitting algorithm.
- **Training:** visible imported brain in an open frame chamber, **LOGISTIC REGRESSION** identity, explicit learning-metaphor label, console, future Train Model location, awaiting-training display and unfilled progress segments.
- **Evaluation:** separate prediction, recall and classification-report monitor locations, yellow trophy/podium and future completion location. No invented metrics.

Six reusable door prefabs provide locked/open states and avoid closing onto the player capsule. Seven room components expose future mission locations; empty guidance/audio anchors prepare later work. No missions, ML/preprocessing, NOVA dialogue or final audio were implemented.

## **Bold, clear text and preview**

All **96 TMP labels are bold** with dark ink against light surfaces. Static inspection finds no overflow or unexpected wrapping. Main headings sit above station captions; short labels and explicitly broken lines avoid dense panels. Eye-level room captures and station close-ups were reviewed for desktop readability. Physical angular readability and seated reach still require user/hardware review.

Open Main and press **Play**, or use **NeuroForge → Phase 02 → Explore Main in Play Mode**. **All doors open automatically in the Editor. F8 closes/reopens them.** Welcome's mint **EDITOR PREVIEW** button also works through the simulator ray and trigger. Preview controller, UI and simulator are tagged **EditorOnly**; preview bypass method bodies are **UNITY_EDITOR** guarded. Production doors serialize as locked. Exclusion is verified in source/configuration; a Phase 02 Android runtime has not been built or tested.

Use **WASD** on QWERTY / **ZQSD** on French AZERTY, **Q/E** snap turn (AZERTY **A/E**), right mouse for head rotation, **Shift/Space + G** for left/right grip, and **T + left mouse** for optional teleport. Full instructions: [Controls and preview](Controls-and-Preview.md).

## **Actual validation evidence**

| Evidence file | Result and scope |
|---|---|
| [Blockout-Validation.json](Blockout-Validation.json) | **23/23** before furnishing; actual CharacterController.Move through six doorways, boundaries and full route. |
| [Furnished-Circulation.json](Furnished-Circulation.json) | **23/23** after furnishing; each closed door stops movement, each open connection and the continuous route remain clear. |
| [Main-PlayMode-Validation.json](Main-PlayMode-Validation.json) | **29/29** on the saved/reopened furnished scene: F8 open/lock/reopen; keyboard walking through all rooms; stable tracked-camera local position; closed-door/outer-wall/desk stopping; both-hand direct grab, ray grab, cartridge socket feedback and removal; incompatible block rejection; real XR UI ray/trigger; T/trigger teleport; locked-boundary rejection; head fade/recovery. |
| [Static-Validation.json](Static-Validation.json) | **14/14**: required references, singletons, bold/non-overflowing labels, heading spacing, shader/material references, simple colliders, layer collision, sole Main build scene and production preview configuration. |
| [Regression-DesktopInput.json](Regression-DesktopInput.json) | **32/32**, rerun in unchanged XRTest: physical-key QWERTY/AZERTY layouts, mouse look, snap, grip, ray, socket, UI, teleport, collision. |
| [Regression-Geometry.json](Regression-Geometry.json) | **17/17** in XRTest. |
| [Regression-PlayMode.json](Regression-PlayMode.json) | **30/30** in XRTest: safety, simulated controller values, interaction/occlusion, landing rejection and tracking-preserving fade. |
| [Preservation-Verification.json](Preservation-Verification.json) | **564/564 original asset files unchanged**, plus XRTest, player prefab, four XR safety scripts and package manifest/lock hashes unchanged against the verified pre-Phase02 backup. |

Main Play tests use synthetic keyboard/mouse input through the production locomotion/XRI paths. Hand/ray poses are explicit test fixtures; fixture placement is not locomotion evidence. Route tests stop within 0.4 m of room centers to tolerate Editor frame hitches. Temporary devices/settings are restored and the suite exits Play Mode. They establish repeatable desktop behavior, not physical controller ergonomics.

Validation found and corrected an EDA table blocking the north doorway, text wrapping/spacing issues, and tool-driven scene edits not being persisted by a dirty-scene-only save. The builder now explicitly marks/saves the scene; Main was reopened before its final passing Play run. Later heading and destination-sign refinements were explicitly saved, reopened and statically checked. Phase 01 scripts and controller configuration were not changed.

Unity MCP confirmed **NeuroForge-VR, Unity 2022.3.62f2**. No compilation errors or missing scripts/material references remain. The inherited Editor-exit **StopSubsystems without initialized manager** warning can appear. Historical optional OpenXR input-migration/alignment notes and the earlier unresolved physical left-thumbstick issue remain documented in Phase 01; no hardware cause or fix is assumed.

## **Assets, performance and screenshots**

See [Asset selection](Asset-Selection.md), [mesh counts](Adapted-Meshes.csv), [performance inventory](Performance-Inventory.md), [full hierarchy](Hierarchy.md) and [screenshots](Screenshots/README.md). Twenty reusable lab prefabs include fourteen adapted models and six doors. Originals remain intact; derivative materials recover existing Meshy textures and cap copies at 1024 pixels. Seven hero meshes receive separate near/far LODs, reducing their near geometry by approximately 69%.

The scene records **271,760 highest-LOD triangles, 420 renderers including inactive LOD/text, 41 materials, seven sampled textures, 123 simple colliders, one realtime light and no realtime shadows**. It is not yet profiled on Quest. Mesh clustering is a first reduction and can distort thin details; the brain remains relatively dense. Occlusion/batching and further retopology should follow measured profiling. License/provenance remains unverified for assets without local license evidence.

Screenshots are actual Unity renders. The overview temporarily hides ceilings; room/station captures temporarily open doors to show the Editor preview. Neither operation removes production ceilings or changes locked start states.

## **Preservation, Git and backup**

Verified pre-Phase02 snapshot: **C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\P02pre-20261208-192643** — 1,141 source files, four APKs and a verified Git bundle. All original model files compared against it retain their SHA-256 hashes.

The local delivery commits include the new lab, derivatives, reports and the previously untracked original model collection so its references are represented in Git. The build-cache ignore rule is now rooted at **/Obj/**, allowing the imported Wavefront **OBJ** source folders to be tracked. No remote publication. Existing ignored Unity/TMP resources and APKs are additionally preserved in the full external backup.

Final backup: **C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\P02-20261208**. **VERIFIED: 1,387 source files, including all 564 original model files; four APKs; complete verified Git bundle.** The snapshot is outside the project on the same computer. Its **Backup-Verification.json** contains per-file SHA-256 values and the exact backed-up HEAD; **Git-Bundle-Verification.txt** records native Git verification. [Backup-Project.ps1](Backup-Project.ps1) copies Assets, Packages, ProjectSettings, Documentation, IDE settings, AGENTS, .gitignore, every existing APK and all Git history in a bundle; each copied file is SHA-256 compared. Generated Library/Temp/Logs caches are excluded. The snapshot is refreshed after this final documentation commit so the verification manifest is authoritative for the delivered HEAD.

Implementation commit: **b77f1ef**. Complete OBJ preservation and Windows verifier correction: **4e06fab**. The final report is recorded in a subsequent local documentation commit. The working tree is clean at delivery; no remote push.

**Stop at Phase 02.** Technical desktop construction is ready for the next approved phase; user visual/technical approval is required before Phase 03. Physical Quest validation remains deferred and does not block future scene construction under the user's policy. Unity is to remain saved on Main, outside Play Mode.
