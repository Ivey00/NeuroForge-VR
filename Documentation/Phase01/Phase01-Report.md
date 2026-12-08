# Phase 01 desktop finalization report

Desktop validation: PASS.
Android build validation: PASS.
Physical Quest validation: DEFERRED until the user explicitly confirms hardware availability.

Technically ready for Phase 02 scene construction under the updated desktop-first validation policy. Phase 02 is NOT authorized yet; wait for explicit user approval. The previously reported physical left-thumbstick failure remains unresolved; its cause is unconfirmed and may involve classroom hardware. Do not report a hardware fix or a measured 72 FPS result.

## Scope and environment

Resumed the existing Phase 01 implementation. Unity MCP confirmed the independent NeuroForge-VR project on Unity 2022.3.62f2, outside Play Mode before changes. URP 14.0.12, XR Management 4.4.0, OpenXR 1.14.3, XRI 2.6.4 and Input System 1.11.2 retained. No package upgrade or new dependency. No headset connection request, ADB operation or physical test was performed during desktop finalization.

NeuroForge_Main, SampleScene, original imported models and Quest locomotion actions/diagnostics are preserved. No models were placed in a laboratory scene or redesigned. No Phase 02 room construction, NOVA dialogue, educational mission, ML or audio implementation.

## Corrections and desktop behavior

Both direct interactors inherited a Default-only physics search mask while grabbables use layer 10. This reproducible defect prevented actual grip-driven direct selection despite older programmatic selection tests. Corrected physicsLayerMask to Grabbable in the existing XRTest scene, reusable NeuroForge_XROrigin prefab and scene builder. It now passes direct selection with each hand and socket extraction driven by simulated grip input. This correction applies to shared interaction settings; Quest locomotion bindings were not changed.

Updated the world-space TMP instructions with QWERTY/AZERTY and simulator controls. Instruction text uses 32-point SDF text; door label 48. Editor mesh inspection confirms neither label overflows (instruction preferred height 330.13 / available 440; door 108.83 / 140).

The existing physical-key movement implementation already supports WASD on QWERTY and ZQSD on French AZERTY. Input System Key.W/Key.A represent physical slots, whose display labels become Z/Q on AZERTY. Validated using synthetic QWERTY and an AZERTY-labelled virtual keyboard; this was not an operating-system keyboard-layout switch or physical keyboard certification. No locale-dependent runtime remapping was necessary.

WASD/ZQSD drives CharacterController.Move on the body, never direct tracked-camera translation. Tests confirm camera local position remains unchanged during walking. Q/E snaps on QWERTY; the corresponding printed keys are A/E on AZERTY. Right mouse rotates the head in simulator Rotate mode. R switches hand rotation/translation mode. Primary navigation remains continuous walking; T and trigger provide optional anchor teleportation.

Simulator XYZ keyboard translation is unbound; simulated stick input uses arrow keys; old resting-hand Q/E and T-left-toggle bindings remain removed. Walking keys do not simultaneously translate the simulated head or hands. Grip is G, trigger is left mouse, hold Shift/Space for left/right controller manipulation. The optional stock simulator help overlay remains disabled because it assumes removed bindings exist. See Controls.md for independent testing.

## Automated desktop evidence

All 79 checks passed after the correction:

- Automated-DesktopInput.json: 32/32. QWERTY WASD body movement with stable camera local position; virtual AZERTY ZQSD; snap turning; right-mouse rotation without head translation; real grip-driven direct grabs/releases for both hands; ray grab/release; socket insertion and grip-driven removal; XR ray hitting the world-space button; simulated trigger click opening the door; T/mouse teleport; held forward input stopping at a locked door; walking through an open doorway; strafe input stopping at the outer wall; forward input stopping at solid furniture; teleport input failing to cross a locked boundary.
- Automated-Geometry.json: 17/17. Actual CharacterController.Move against four surrounding walls, diagonal corner, corridor, locked/open door, table and floor; head/occlusion queries; unsupported teleport destination; layers, singleton objects and grabbable count.
- Automated-PlayMode.json: 30/30. Existing locomotion, simulated sticks, optional teleport state, programmatic select/release and UI-event checks, socket behavior, obstruction filters, occupied landing rejection, head-clipping fade/full wall crossing/recovery and offset-capsule door closing protection.

Tests use synthetic keyboard/mouse input and simulator devices. Fixture poses aim hands and rays precisely; direct/ray grip, UI trigger and teleport input then travel through XRI selection/raycast paths. Programmatic tests remain labelled separately. Temporary devices/settings are restored and each suite exits Play Mode automatically. Test code is compiled only in Editor.

Repeat via Phase01PlayValidation.BeginDesktop() / Begin() using MCP. Outside Play Mode, Phase01Validation.RunGeometry() checks scene geometry. None of these tests certifies physical Quest comfort or performance.

## Collision and project audit

Capsule radius 0.28 m, skin 0.025 m, step 0.2 m, height clamp 0.9–2.2 m. Continuous speed 1.5 m/s; snap 30 degrees / 0.3 s. Environment layer 8 collides with Player 9 and Grabbable 10. Player/held-prop collision is disabled to prevent prop-driven pushing. Direct overlap queries now include layer 10; ray queries include solid environment and props. UI has environment occlusion and head-to-controller visibility gating.

Head safety runs before XRI locomotion. Penetration or crossing from the last safe tracked-head position fades the view and blocks artificial locomotion without overriding tracked transforms. Capsule sizing stays at its last safe values during clipping. Teleport requires clear sight, supporting floor and an unoccupied capsule including prop colliders. Door closing checks the actual offset capsule bounds.

Saved/reopened Main and XRTest successfully. No missing scene scripts or compilation failure. One camera, AudioListener, EventSystem and XR Interaction Manager. Main remains the sole production build scene; test builds explicitly supply XRTest and preserve production configuration.

Known warnings: optional PoseControl/StickControl migrations; OpenXR 4 KB library alignment; Editor Play Mode exit can emit StopSubsystems-without-initialized-manager. No simulator help-overlay exception remains. OpenXR Android project validation previously passed with two optional warnings; no provider changes were made. The 4 KB library was previously compatible with the measured Quest 2 Android 14/4096-byte page configuration; no claim is made for future firmware or 16 KB devices.

## Android build validation

Final desktop-validated scene APK: Builds/Android/NeuroForge-Phase01-XRTest-DesktopFinal.apk.
Build job build-e6a916c787 succeeded in 38.848 seconds, zero errors and three known warnings. Development / IL2CPP / ARM64; minimum API 29, target API 34; Vulkan/Linear foundation retained. BuildReport names XRTest. APK v2 signature verifies. The APK's serialized level0 contains the new WASD/ZQSD instruction text, confirming the updated scene is packaged.

Size 44,233,311 bytes. SHA256: 89CBEF32C394C4B53D9E26A03167732BCD58E32F514B96DC6593B678C387A47A.

This build was NOT installed or launched: hardware is unavailable by user instruction. Existing Phase00, deployed Phase01 and diagnostics APKs remain unchanged and are included in preservation. Development-only Quest input diagnostics are retained. Historical deployment and user feedback are archived in PreDesktop-Report.md and Build-Deployment.json; those records do not describe a current physical validation pass.

## Physical validation policy and Phase 02 readiness

Physical Quest locomotion, comfort, controller input, rendering and 72 FPS measurements remain DEFERRED. Historical cube grabbing was user-confirmed; historical left-stick walking failed. The actual cause remains unconfirmed. No headset or ADB request should occur until the user explicitly confirms availability.

Per updated user requirements, physical validation is not a prerequisite for future scene construction. The desktop locomotion, collision and interaction gate has passed, and Android build compatibility is verified. The project is technically ready for Phase 02 once the user approves it. Full device validation remains necessary before delivery.

## Preservation

Desktop-AssetBaseline.json records all 564 current imported model, texture, material and metadata files. All baseline SHA256 values matched after finalization. The earlier 262-file preservation baseline is retained. Original assets were not modified or deleted. Existing untracked Phase 02 model additions are backed up as source without being staged into this validation code commit.

The previous long Phase01-Quest-Diagnostics backup attempt was incomplete due to a Windows path-length failure. It is not a verified recovery source. A new short-path external backup replaces that attempt and includes complete Assets/Packages/ProjectSettings/documentation, all existing APKs and Git history as a verified bundle. Its exact path, commit and verification record follow below.

Unity is saved outside Play Mode. No Phase 02 work has begun.

Final verified external backup: C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\20261208-184537. This short path replaces the interrupted long-path attempt. Backup-Verification.json records source checksums, unchanged imported assets, all four APK checksums, Git bundle verification and the preservation commit. Git work commit is recorded in Commit-Record.txt by a following record commit. Same-disk source backup; off-device recovery remains unverified.
