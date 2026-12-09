# **Welcome Room finalization**

**9 December 2026 — desktop functional gate: PASS.** Human visual/audio approval remains **pending**. Physical Quest validation is **deferred**. This delivery changes Welcome and its existing Data Import doorway only; it does not implement the next mission.

## **Visuals and interactions**

All four supplied PNGs are applied: the roadmap replaces the old title/stage presentation, the gold artwork becomes the Start surface, the badge labels the Welcome side of Door 01, and the reception graphic covers a dedicated front fascia with normalized **0–1 planar UVs**. Original desk geometry and collision remain intact. Old visual elements are retained inactive for reversibility.

The original imports rounded non-power-of-two dimensions. Separate byte-identical texture derivatives use **NPOT None**, clamp wrapping, transparency-aware mipmaps and ASTC 4×4 on Android. Actual proportions are retained: roadmap **2146×733**, Start/sign **2172×724**, desk **1774×887**. Source PNGs and their metadata are unchanged. No image was regenerated or stretched.

The existing Start placeholder is finalized with world-space XR UI and a direct-select collider. Ray/trigger activation is tested through XRI; direct selection uses the existing wall-occlusion filter. The trigger provides immediate disabled-button/completion feedback, sets a once-only **WelcomeCompleted** state and raises an integration event. Only Door 01 opens; directional floor arrows appear. No camera turn, teleport or tracking override occurs.

**Automatic all-room preview is disabled**, including its F8 handler and UI. The original Editor-only objects remain present. This intentional change makes Welcome progression meaningful; the older Phase 02 preview instructions are historical for the pre-story scene.

## **NOVA, audio and timing**

The original **NOVA-Speech.mp3** is used directly: mono, 44.1 kHz, **37.64245 s**. The entry delay measures two actual seconds after the player is first detected in Welcome, including after a slow Editor startup. Entry playback occurs once per Play session. Skip/replay are independent of completion; replaying never relocks the door or resets progress. No cross-session save system or later mission manager was introduced.

NOVA uses a lightweight whole-model procedural greeting, gentle yaw toward the player, subtle idle bob/rock and speaking eye accents. The Meshy model has no authored articulated greeting animation; this does not claim a rigged arm wave. The learning hologram uses the existing brain's **13,797-triangle distant LOD**, enforced at runtime, plus a small projector and hover/reveal animation. Six small primitive models illustrate the workflow without running ML.

The recording was decoded locally for analysis and aligned with a temporary local English speech model. Its recognized words match the user's supplied script. [Audio-Word-Times.json](Audio-Word-Times.json) retains the word timing estimates and confidence values. No audio was uploaded, downloaded as a replacement, or generated. The analysis environment/model remains outside Unity dependencies; temporary analysis files are excluded from source delivery.

| Cue | Seconds into the actual clip | Behavior |
|---|---:|---|
| Greeting | **0.00** | Eye accents and greeting motion |
| Machine learning question | **9.70** | Brain reveal |
| Collect data | **20.92** | Data miniature / Import highlight |
| Clean | **21.92** | Scanner miniature / Clean highlight |
| Hidden patterns | **22.72** | Chart miniature / Explore highlight |
| Split preview bridge | **23.78** | Separate train/test cubes / Split highlight |
| Train a model | **24.14** | Learning miniature / Train highlight |
| Put intelligence to the test | **25.72** | Trophy miniature / Evaluate highlight |
| Press Start Adventure | **33.88** | Gentle pulse, button-facing NOVA and instruction |

The recording does **not explicitly say dataset splitting**. That visual is a brief bridge between patterns and training; no missing spoken sentence is invented. Twenty-two short bold subtitle cues use the supplied wording and actual audio time. ASR boundaries are estimates, not sample-perfect human annotations; perceptual synchronization remains on the manual approval checklist.

Voice has a separate high-priority source at 0.9 volume. An optional ambient source ducks to 20% of its configured level during speech. Activation, hologram, button, completion, unlock and ambient **AudioClip** fields are exposed; absent clips are safe. Only the supplied voice is assigned. No random sound assets, synthesis, extra realtime lights, bloom or renderer packages were added.

## **Validation and preservation**

| Evidence | Result |
|---|---|
| [Play-Validation.json](Play-Validation.json) | **37 Play checks**: actual natural audio playback, entry delay, cue reveals, lighter hologram LOD, subtitles, pulse, replay/skip, XR ray/trigger completion, once-only progression, locked-boundary occlusion, walking and furniture/wall safety. |
| [Static-Validation.json](Static-Validation.json) | **16 checks** on the saved/reopened scene: references, artwork, aspect handling, UVs, inactive originals, locked defaults, preview exclusion, materials, singletons and sound configuration. |
| [Circulation-Validation.json](Circulation-Validation.json) | **23/23** actual CharacterController.Move geometry checks, including locked/open doorways, complete route and exterior boundaries. Temporary inspection door states are restored. |
| [Regression-DesktopInput.json](Regression-DesktopInput.json) | **32/32** in unchanged XRTest: QWERTY/AZERTY, mouse, snap, direct/ray grabs, socket, UI, teleport and collision. |
| [Regression-Geometry.json](Regression-Geometry.json) | **17/17** in XRTest. |
| [Regression-PlayMode.json](Regression-PlayMode.json) | **30/30** XRTest safety/interaction checks. |
| [Preservation-Validation.json](Preservation-Validation.json) | **588 protected files unchanged**, including originals, supplied graphics/voice and metadata, player, XR safety/input scripts, XRTest and package definitions. |
| [Other-Room-Preservation.json](Other-Room-Preservation.json) | **1,104 serialized blocks in Rooms 02–07 unchanged**, including prefab instance modifications, compared with the pre-edit snapshot. |

Tests use temporary input devices and controller/body pose fixtures to establish repeatable interaction paths. Measured movement uses the real keyboard-to-CharacterController path; fixture placement is not claimed as locomotion. Cleanup restores native keyboard/mouse, removes test devices and exits Play Mode. New test names are included in interrupted-test recovery.

The scene was explicitly saved and reopened. No compilation errors, runtime exceptions or missing scene references remain. The inherited Editor-exit **StopSubsystems without initialized manager** warning may appear. No Unity, URP, OpenXR, XRI or input upgrade was performed.

**Not claimed:** human approval of audio balance, physical Quest interaction/reach, headset readability/comfort, 72 FPS, a new Android build or successful physical deployment. The four existing APKs are retained. See [manual review](Manual-Validation.md).

## **Delivery**

Before/after and actual Play captures: [screenshot index](Screenshots/README.md). Runtime components are **WelcomeExperience**, **WelcomeAudio**, and the editable **WelcomeTimeline** asset. **WelcomeBuilder** is guarded against rebuilding an already authored Welcome; use ordinary scene/Inspector editing for refinements. **WelcomeAudit.Run()** and **WelcomePlayValidation.Begin()** provide repeatable checks, with Main open outside Play Mode.

Verified pre-edit baseline: commit **f7f02cf**, external snapshot **C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\Wpre-20261209** (1,401 source files, four APKs and verified Git history).

Final snapshot: **C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\Welcome-20261209**. Its **Backup-Verification.json** records the exact delivered commit and per-file SHA-256 verification; **Git-Bundle-Verification.txt** records Git validation. The snapshot is outside the Unity project on the same computer and includes original assets, metadata, source, Git history and the existing APKs. Generated Unity/analysis caches are excluded.

**Stop after Welcome.** Unity is left saved on Main, outside Play Mode. Wait for the user's visual and functional approval before changing Room 02 or adding educational missions.
