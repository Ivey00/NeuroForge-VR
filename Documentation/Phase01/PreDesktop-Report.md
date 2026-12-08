# Phase 01 validation report

Status: PARTIAL PASS — 47 automated checks pass, but Quest left-thumbstick locomotion FAILED in user testing. Cube grabbing is user-confirmed. The headset is now unavailable (class has ended), so the physical navigation defect is unresolved. Phase 02 must not start.

## Scope and preserved foundation

Resumed the existing implementation from commit 899cc55; did not regenerate the scene or rebuild the foundation from scratch. Unity MCP verified C:/Users/pc dell/Documents/MTI/Base TI/NeuroForge-VR on Unity 2022.3.62f2. Editor confirmed outside Play Mode before changes. Phase 00 URP 14.0.12, XR Management 4.4.0, OpenXR 1.14.3, XRI 2.6.4, Input System 1.11.2 and Android IL2CPP/ARM64/Linear/Vulkan settings retained. No Unity/package upgrade or new dependency.

NeuroForge_Main and SampleScene remain preserved. Main is the only enabled production build scene. Test builds supply NeuroForge_XRTest explicitly, so production settings are unchanged. Reopened Main and XRTest after validation. No missing scene scripts or compilation failure detected. No final rooms, educational missions, NOVA dialogue, ML or audio implemented.

## Corrections

- Disabled only the optional simulator help-overlay prefab: its UI indexed controls from deliberately removed XYZ bindings, causing ArgumentOutOfRangeException. Simulator operation remains enabled; controls are documented separately. Removed unused gaze sample initialization from the scene.
- Replaced empty right-move/left-turn channels with named Vector2 actions using scaleVector2(x=0,y=0). This preserves left-only continuous movement/right-only snap turning and avoids observed Input System ReadInput/ApplyProcessors exceptions for empty channels. Other standard sample actions remain unchanged.
- Safety now runs at -230, navigation gating at -220, before XRI locomotion at -210. Previously the controller driver could reposition the capsule before head clipping was detected. When head-blocked, capsule dimensions/centre stay at their last safe values; tracking is untouched, image fades and artificial locomotion pauses. Returning clears the fade. A segment from the last safe head position also detects a head that moves completely beyond a wall.
- Teleport landing requires supporting environment geometry and a capsule clear of both static environment and Grabbable-layer props. Unsupported outside-floor targets are rejected. Visibility and locked-door checks remain enforced.
- Door closing checks the actual Character Controller bounds, including horizontal room-scale offset, rather than only XR Origin position.
- Preserved/saved reusable NeuroForge_XROrigin.prefab and existing XRTest scene. No scene regeneration was used for these corrections.

## Automated evidence

Automated-Geometry.json: 17/17 PASS. Tests call CharacterController.Move on the actual scene capsule, not merely inspect colliders. Covered closed door stopping at z=1.57, open doorway passage, east/west/north/south walls, diagonal outer corner, narrow corridor, table, supporting floor, obstruction/head queries, singleton counts, three grabbables, physics collision matrix and unsupported teleport destination rejection.

Automated-PlayMode.json: 30/30 PASS after corrections. Covered WASD in four directions; desktop snap; standard move/snap provider paths; teleport aim pausing/resuming locomotion; simulated left stick through the saved action binding; simulated right-stick snap; programmatic left/right direct select/release and ray select; automatic socket insertion and removal by a hand interactor; grab filter and UI ray obstruction across locked door; programmatic UI button event opening/locking with text feedback; blocked doorway teleport; successful visible-anchor teleport; prop-occupied capsule rejection; head overlap fade, complete wall crossing remaining blocked, recovery; room-scale capsule preventing door closure.

The test harness is Editor-only. It temporarily uses synthetic input, isolates physical pointer/keyboard input, restores input settings/devices, and stops Play Mode automatically. Tracking is suspended only within the manual-pose test fixture to simulate penetration; production tracking is never overridden. Tests are repeatable through Phase01Validation.RunGeometry() outside Play Mode and Phase01PlayValidation.Begin() via MCP. No artificial .NET test project or new package was created.

Earlier diagnostic runs exposed a nondeterministic forced socket-release test (socket could recapture before extraction); final check removes via a holding hand interactor. Earlier input/head checks exposed real empty-channel and update-order issues; these were corrected before the final 30/30 result. Programmatic selection/UI events do not certify physical grip/trigger mapping or real ray-pointer clicks.

## Configuration checks

One active camera, AudioListener, EventSystem and XR Interaction Manager. Character Controller radius 0.28 m, skin 0.025 m, step 0.2 m, height clamp 0.9–2.2 m. Simulated initial head height was about 1.36 m; real tracking height remains a headset check. Continuous movement 1.5 m/s; snap 30 degrees / 0.3-second debounce. No flying/climbing/grab locomotion or continuous turn enabled.

Layers: Environment 8, Player 9, Grabbable 10. Environment-player and environment-prop collisions enabled; player-prop collisions disabled to stop held props pushing the capsule. World-space UI has environment occlusion. Direct/ray filters check head/hand/target visibility; controller rays starting beyond walls are disabled. Teleport is optional and limited to explicit visible anchors with clear supported landing capsules.

WASD drives CharacterController.Move, not the tracked camera. Q/E snaps around the head through XROrigin. Simulator translation bindings were removed, stick simulation uses arrow keys and T aims teleport. When simulating a stick, release arrow keys while still holding Shift/Space so the selected simulated controller recentres. See Controls.md. Simulator root is EditorOnly and excluded from Android.

## Console and XR validation

No compilation failure or missing scripts in final Editor audit. XR Project Validation: zero errors; two optional PoseControl/StickControl migration warnings retained for validated sample compatibility. They do not block building. OpenXR ARM64 library remains 4 KB aligned; the earlier Quest 2 query verified Android 14/API 34/PAGE_SIZE=4096. No support for 16 KB devices or newer firmware is claimed without validation.

Editor Play Mode exit still emits 'Call to StopSubsystems without an initialized manager'. It did not prevent simulator tests or the build; retain as an Editor lifecycle warning to monitor, not a passed headset result. Reloads can transiently disconnect MCP. Latest test run had no simulator UI or input processor exceptions.

## Imported model preservation

User-added third-party/Meshy content under Assets/_NeuroForge/Models was not deleted, replaced, converted or modified. No model C# import blocker was found. ImportedModels-Integrity.json records a baseline SHA256 for 262 original files (118,229,980 bytes). Recheck before final preservation confirms unchanged content. These pre-existing untracked model additions are included in the external source backup without staging them into the validation code commit.

## Manual gate

Physical left/right controller grips and triggers, tracked head/controller poses, readable stereo UI, actual ray-pointer clicks, real walking comfort, headset collision approaches, socket handling and fade comfort remain unconfirmed until the user reports results. A successful build/install/launch does not pass these checks. 72 FPS remains an unmeasured target. See Manual-Validation.md and Controls.md. Stop after Phase 01; explicit approval is required for Phase 02.

## Build, deployment and preservation

Initial build job build-3d9ec3df39 succeeded in 408.517 seconds, 0 errors, 3 warnings. It was superseded by a sequential rebuild after the final door, input and head-safety corrections; no concurrent duplicate build was launched. Final build job: build-b8872e4b27. Output: Builds/Android/NeuroForge-Phase01-XRTest.apk.

Final job result, APK signature/ABI/hash, ADB deployment outcome, final Editor state, Git validation commit and exact verified backup location are recorded below once available.

Final build/deployment evidence (2026-12-08):

- build-b8872e4b27 SUCCEEDED in 43.352 seconds, 0 errors / 3 known warnings. The completed initial build was superseded sequentially, not duplicated concurrently.
- BuildReport scene steps name only Assets/_NeuroForge/Scenes/NeuroForge_XRTest.unity; options include IL2CPP, Development and DetailedBuildReport.
- Final APK size: 44,237,541 bytes. SHA256: 7397048A1D206E731E39903C6722D7A7BC2CDEDCA3C6893E31DE0D378ABFA2DD. MCP summary total 535.43 MB includes build data and is not the APK file size.
- apksigner verification succeeded (v2 signature, one signer). aapt verified com.neuroforge.vr 0.1.0/code 1, UnityPlayerActivity, arm64-v8a, minimum API 29 and target API 34.
- ADB was initially unauthorized, then authorized; briefly disconnected after build. User reconnected it. Final adb install -r returned Success on authorized Quest 2.
- am start -W returned Status: ok / COLD launch of com.neuroforge.vr/com.unity3d.player.UnityPlayerActivity. App PID 19704 was present and the activity was focused. A later PID query confirmed the process remained running.
- Quest-Startup.log captures this process's startup: OpenXR reports Vulkan, Oculus Touch Controller Profile (17 actions), two swapchain views and XR session reaching FOCUSED. No Exception/FATAL/Error lines were found in the captured filtered startup sample. This is a startup check, not a complete runtime soak or performance profile.
- Quest queried again: Android 14, PAGE_SIZE=4096. The 16 KB library alignment warning does not block this measured 4 KB configuration.
- Final Editor audit: correct root, not playing, not building, scriptCompilationFailed=false, XRTest active, NeuroForge_Quest pipeline, production scene list Main-only. Imported model baseline hashes: all 262 files unchanged. Code/document diff whitespace check passed; generated Unity YAML formatting was left intact.
- Physical gameplay, readability, tracking comfort and 72 FPS remain unconfirmed. The user was given the headset checklist and asked to report individual results; deployment success alone is not sufficient for PASS.

Detailed machine-readable results: Build-Deployment.json, Automated-Geometry.json, Automated-PlayMode.json. Manual checks: Manual-Validation.md. Local Git validation commit and verified external backup follow below.

Verified external backup location: C:\Users\pc dell\Documents\MTI\Base TI\NeuroForge-VR-Backups\Phase01-Validated-20261208-181002. Contains complete source (including untouched imported models), final APK under Artifacts, Git Repository.bundle and Backup-Verification.json with SHA256 checks. Same-disk backup; off-device disaster recovery is not established. Validation commit is recorded in Commit-Record.txt by a following record commit.

User feedback: cube grabbing works (hand/method not specified). The user reported being unable to walk with WASD; context and left-thumbstick result have been requested. WASD is intentionally desktop-simulator-only; standalone Quest uses left-stick movement. Do not mark physical locomotion as passed from this report. Editor was read back outside Play Mode during this feedback. Unity's automatic cleanup of transient build-time XR preloads was committed as dd5e14d; the actual source settings match the verified backup copy.

Latest delivery backup (includes user feedback and preload cleanup commit): C:\Users\pc dell\Documents\MTI\Base TI\NeuroForge-VR-Backups\Phase01-Delivery-20261208-181341. See Backup-Verification.json for source/APK hashes and Git bundle verification.

## Confirmed headset defect — supersedes earlier pending navigation notes

The user clarified that this was the Quest APK and the LEFT thumbstick also fails to move the player. This is a real reported headset validation failure, not merely a WASD/Quest control misunderstanding. Cube grabbing works; hands/method and right-stick turning are not confirmed. The user then reported Quest 2 is no longer available after class.

No root cause has been proven and no fix to this physical failure is claimed. The saved move action references the same default input asset enabled by InputActionManager, binds <XRController>{LeftHand}/{Primary2DAxis}, and has speed 1.5 m/s; Editor simulation passed. These checks cannot determine the missing on-device behavior.

Prepared development-only logging in PlayerSafety: every two seconds on device, records raw left XR axis/device validity, movement action enabled/control count/value, provider enabled state, locomotion-system busy state, head-blocked/teleport-aim flags, capsule state and body position. It is inactive in Editor tests and absent from non-development players. No speculative locomotion framework change was made. Diagnostics APK: Builds/Android/NeuroForge-Phase01-XRTest-Diagnostics.apk; build job build-758e9684f1. This artifact is for collecting evidence, not a claimed fix, and cannot be deployed while hardware is unavailable.

Next class: follow Quest-Diagnostics.md, keep USB attached, collect logs while pushing the left stick, then resolve the observed input/provider/collision state and repeat physical tests. The original deployed XRTest APK remains preserved separately so its hash still identifies the version the user tested.

Diagnostics build result: SUCCEEDED, 0 errors / 3 known warnings, 42.365 seconds. APK signature verified. Size 44233311 bytes; SHA256 6ACB802501EA74DFD390523B9A9994B702A11C053A60F9383252B610B6E85844. Not deployed: headset unavailable. No physical locomotion fix claimed.

Latest preservation snapshot after confirmed Quest navigation failure: C:\Users\pc dell\Documents\MTI\Base TI\NeuroForge-VR-Backups\Phase01-Quest-Diagnostics-20261208-181814. Includes source, untouched imported models, both deployed and diagnostics APKs, Git history and SHA256 verification manifest. This snapshot supersedes earlier delivery status; hardware locomotion remains unresolved.
