# Phase 01 validation checklist

Current status: PARTIAL PASS. Runtime checks and APK generation pending Unity Editor recovery; do not treat this checklist as passed tests.

1. If responsive, stop Play Mode. If a dialog is visible, record its exact text. Reconnect MCP; refresh and resolve compilation/Console errors before testing. Do not kill unrelated processes or open a duplicate Editor on this project.
2. Open NeuroForge_XRTest. Run NeuroForge > Phase 01 > Validate Geometry outside Play Mode; inspect Automated-Geometry.json and fix every failed result. Builder is available for deliberate regeneration but overwrites the technical scene; do not use it after manual scene changes without preservation.
3. Enter Play Mode. Test WASD in all directions and Q/E turning; the player capsule must stop at walls, locked door, table, corridor sides and diagonal corners. Confirm floor stability. Check controls in Controls.md. No duplicate camera, listener, EventSystem, interaction manager or simulator should exist.
4. Manipulate left and right simulated controllers (Shift/Space), grip G, trigger left mouse. Direct-grab and ray-grab each colored cube, release onto table/floor, insert/remove in socket. Test both hands. Confirm cubes cannot be selected through walls/locked door, even when simulated hand extends past geometry.
5. Use world-space UI trigger to unlock door. It must update text and remove the door obstruction. Walk through; return and lock again. Closing must not trap the capsule in the opening. UI must not work through a wall or while head is faded.
6. Hold T/right B to aim teleport; trigger confirms. Try all visible anchors. Across closed door/walls, blocked landing capsule and outside environment must be rejected. Open door and stand with a clear sight line before trying second-room anchor. Movement must pause while aiming. Release aim to resume.
7. In a safe physical area, lean head slowly into virtual wall; image should fade, with no forced head movement. Move back to recover. Do not approach real walls. Desktop head-position manipulation can check logic, but does not certify headset comfort.
8. Stop Play Mode, save scene. Build with NeuroForge > Phase 01 > Build Quest Test APK. Output Builds/Android/NeuroForge-Phase01-XRTest.apk; Main-only production build scene must remain unchanged. Verify Console/build result, signature and ARM64 ABI.
9. Check bundled adb devices -l. Accept USB debugging in Quest if unauthorized. Install with adb install -r Builds/Android/NeuroForge-Phase01-XRTest.apk and launch com.neuroforge.vr/com.unity3d.player.UnityPlayerActivity. This replaces Phase 00's installed package. Controllers are needed for this test.
10. Repeat walking/corners/locked door, both-hand direct/ray grabbing, socket, UI and anchor tests in headset. Confirm readable text, tracking, fade recovery and comfortable turning. Report each PASS/FAIL with reproduction details. 72 FPS needs real device profiling; no current performance claim.

Main remains reserved for the final laboratory. No educational missions, final rooms, NOVA dialogue, ML or audio implementation belongs to this phase. Stop after Phase 01 and await explicit Phase 02 approval.
