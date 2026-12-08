# Phase 00 validation report

Status: PARTIAL PASS — 2026-12-08. Phase 01 has not started.

## Verified outcome

The existing Android build succeeded; the APK was verified and installed on an authorized physical Quest 2. Launch was attempted, but Quest intercepted it with a controllers-required system dialog. The user confirmed controllers are unavailable. Application startup, stereo rendering and physical visual validation therefore remain PENDING, not passed.

## Initial audit and foundation

Independent root: C:/Users/pc dell/Documents/MTI/Base TI/NeuroForge-VR. Live Unity MCP confirmed Unity 2022.3.62f2, Android target, NeuroForge_Main active, no build or compilation in progress, scriptCompilationFailed=false and Play Mode off. Unity was not upgraded. Initial project used SampleScene and URP-HighFidelity; SampleScene is preserved. Force Text serialization and Visible Meta Files were already configured.

Created Assets/_NeuroForge hierarchy, separate ThirdParty folder, minimal Main and XRTest scenes, AGENTS.md, roadmap, Unity .gitignore and local Git repository. Both new scenes were reopened in the Editor and each contains only Main Camera and Directional Light. Main is the sole enabled build scene. No locomotion, interactions, rooms, gameplay, robot, audio or ML logic was implemented. Vendor-generated settings remain in Assets/XR and Assets/XRI.

VS Code is the configured external editor and Unity/C#/C# Dev Kit extensions are installed. No project-owned test assemblies exist, explaining the test-discovery notification; no artificial test projects or .NET dependencies were added. Debugger attach is not verified.

The earlier UDP 56778 warning was investigated with netstat: its owner was the current Unity Editor, not an identified unrelated process. Coexisting IDE integration initialization was a possible explanation, not proven. No process termination or firewall change was performed. Earlier Console layout errors traced to UnityEditor.WindowLayout.Unmaximize and DockArea.WindowMaximizeStateOnDoubleClick, not project scripts. Latest Console read showed build warnings, success and historical unauthorized-device messages; ADB authorization was subsequently granted.

## Package and rendering configuration

- URP 14.0.12.
- XR Plug-in Management 4.4.0.
- OpenXR 1.14.3.
- XR Interaction Toolkit 2.6.4.
- Input System 1.11.2; Input System-only mode verified live after restart.
- Full resolved inventory: Packages/manifest.json and packages-lock.json.

No competing XR framework or full Meta SDK added. Quest URP loads in the Editor with 4x MSAA, render scale 1, HDR/depth/opaque textures off, additional lights and real-time shadows off, forward renderer and no renderer features. All quality overrides reference it. No original project materials required migration. Headset rendering is pending. 72 FPS is a target, not a measured result.

## Android and XR

Product NeuroForge VR; identifier com.neuroforge.vr; IL2CPP; ARM64 only; Linear; Vulkan; minimum API 29; target API 34. Bundled SDK platforms 34–36, NDK 23.1.7779620 and OpenJDK 11.0.14.1 were found; the successful build exercised the toolchain. Android is active and selected.

Android OpenXR loader is registered under com.unity.xr.management.loader_settings, initialization/automatic loading/running enabled. Meta Quest Support and Oculus Touch Controller Profile enabled, single-pass instanced rendering. XR Project Validation was rerun: zero errors, two optional migration warnings.

## Build and APK verification

Existing job build-849fab44dd succeeded; no duplicate build launched.

- Completed 2026-12-08 16:09:45 Europe/Paris; duration 694.445 seconds.
- Errors: 0; warnings: 3 (two optional input migrations and native alignment).
- APK: Builds/Android/NeuroForge-Phase00.apk.
- Actual file size: 31,096,766 bytes. MCP reports 503.49 MB as build summary total; this is not the APK file size.
- SHA256: 0627D91EC1A49F86A1F4E9F277D92E12998BF72711AD982FACBFE3396B8D8173.
- aapt verified package com.neuroforge.vr, version 0.1.0 (code 1), min/target API 29/34, native ABI arm64-v8a and UnityPlayerActivity launcher.
- apksigner verify succeeded with APK signature scheme v2, one signer. This is a development APK, not a production store submission.

## OpenXR 16 KB alignment investigation

llvm-readelf confirms the installed OpenXR ARM64 library LOAD segments have alignment 0x1000 (4096 bytes), matching the warning. Android's 16 KB requirement concerns devices configured for 16 KB memory pages; it does not mean every Android 15+ device uses them.

ADB identified the connected device as Quest 2 and read Android 14 / API 34 and getconf PAGE_SIZE=4096. Therefore this warning is not a 16 KB compatibility blocker for this verified headset configuration. Installation succeeded. This does not establish application startup, and does not certify future firmware, other headsets or 16 KB devices. No Editor/package upgrade or unnecessary dependency was introduced.

Reference: https://developer.android.com/guide/practices/page-sizes

## Optional PoseControl and StickControl migrations

Reviewed the installed OpenXRProjectValidation.cs. Both rules explicitly set error=false and errorEnteringPlaymode=false. Fixes add USE_INPUT_SYSTEM_POSE_CONTROL and USE_STICK_CONTROL_THUMBSTICKS defines across Android, Standalone and WSA. PoseControl switches to InputSystem.XR.PoseControl; StickControl changes thumbstick control types and exposes directional/axis controls, potentially affecting type-dependent code or bindings.

Decision: retain validated package defaults in Phase 00. These warnings did not prevent build or installation. Before Phase 01 input implementation, choose control types deliberately and validate action bindings, simulator and XRI compatibility. No actions or controller code were created merely to hide these warnings.

## ADB and device outcome

Initially connected but unauthorized. User accepted USB debugging; adb devices -l then reported an authorized Quest 2. adb install -r returned Success.

am start -W returned Status: ok, but Activity was com.oculus.vrshell/.systemdialog.launchcheck.LaunchCheckControllerRequiredDialogActivity, not UnityPlayerActivity. No com.neuroforge.vr PID was returned. User confirmed controllers unavailable. The app was installed and a launch request sent; the application itself was NOT verified running. Do not bypass the device prompt or add hand-tracking dependencies to this phase.

## Validation classification and remaining actions

Automated/Editor PASS: root/version, compilation state, package resolution, player settings, XR registration/features/stereo, XR validation with documented optional warnings, URP asset loading, both scene reopen operations, build scene, successful Android build, APK identity/ABI/signature/hash, Git preservation.

Physical device automated PASS: authorized ADB connection, model/OS/page-size queries and APK installation.

PENDING manual/hardware: provide/wake controllers, accept Quest launch dialog, confirm actual app startup, stereo image and visual stability, inspect startup logs after launch. Empty scene has no XR rig or interaction content; do not expect or claim tracking/navigation/interactions. Performance/72 FPS profiling and future navigation validation are not completed. VS Code debugger attach also remains unverified.

Editor was saved and left outside Play Mode. No unrelated project or remote repository was modified. See Manual-Validation.md for simple steps.

## Preservation

Baseline: 1d1edb381487af833858b669acd7a81bee5c1b29. Foundation: a8937caf5fbcd46a2ccb80509677c893ab8c8536. XR continuation: 4badd4c8bee0d67b31360a3d1636d0b389a664af. Validation commits are recorded in Commit-Record.txt; the record commit follows the work commit to avoid a self-referencing hash.

Earlier verified backups: C:/Users/pc dell/Documents/MTI/Base TI/NeuroForge-VR-Backups/Phase00-20261208-154651 and Phase00-20261208-160333. Latest validation backup location is recorded below. Backups are outside the project on the same disk; off-device recovery is not established. Source, metadata, package lock, settings, documentation and Git history are preserved. The latest backup also preserves the verified APK separately from Git.

Build cleanup: Unity restored PlayerSettings.preloadedAssets to an empty list after building; temporary build-time XR preload entries are not kept in the source settings. XR loader configuration remains registered in EditorBuildSettings.

Latest validation backup: C:\Users\pc dell\Documents\MTI\Base TI\NeuroForge-VR-Backups\Phase00-20261208-162032. Git history stored as Repository.bundle to avoid concurrent Git maintenance races. Backup-Verification.json records source/APK SHA256 checks.

User confirmation received with Phase 01 brief: the application launched successfully and the user saw the scene inside the physical Quest 2. This confirms deployment and visible scene only; it does not validate performance, tracking, interactions or navigation.
