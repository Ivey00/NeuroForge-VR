# Phase 01 manual validation

Automated checks are recorded separately in Automated-Geometry.json and Automated-PlayMode.json. They do not establish physical controller or comfort results.

1. Wear the Quest in a clear play area and wake both controllers. Accept USB debugging for this computer if prompted. The test APK replaces the installed Phase 00 app, using the same com.neuroforge.vr identifier.
2. Open NeuroForge VR. Confirm the bright two-room technical test scene appears, the text is readable, the floor/height feels correct, head motion tracks naturally, and there are no duplicate views or black frames.
3. Use the LEFT stick to walk forward/backward/sideways; use the RIGHT stick to snap turn. Walk toward each wall, diagonal corner, table, corridor side and closed orange door. Artificial movement must stop at solids; keep real walking inside your safe physical area.
4. Aim at the door panel and press a trigger. The button must change DOOR LOCKED to DOOR OPEN. Walk through the corridor; return and relock. Neither a hand nor ray placed beyond a wall should grab objects or activate UI through it. A door must not close onto the player standing in its opening.
5. With each hand, grip a colored cube directly, release it onto the floor/table, then ray-grab it and release. Check physical collisions and reach. Insert a cube into the turquoise socket and remove it by grabbing again; it must not remain stuck or immediately recapture a cube held in your hand.
6. Hold RIGHT B to aim at a turquoise anchor, press trigger, then release B. Only visible, supported and unoccupied anchors should teleport. Closed door/wall, occupied landing capsule and outside-floor destinations must be rejected. Left-stick walking must remain available after releasing B.
7. While stationary in a clear real area, gently lean toward a VIRTUAL wall: the image should fade without pushing your real head backward. Retreat to clear it and restore movement. Stop if uncomfortable; do not approach a real wall.
8. Exit using the Quest system menu. Report each check PASS/FAIL with exact steps. Smoothness is subjective until measured; no claim of 72 FPS is made without device profiling.

Desktop: use Controls.md and repeat navigation, collisions, grabs/socket and UI in Play Mode. Automated geometry menu: NeuroForge > Phase 01 > Validate Geometry (outside Play Mode). Play validation entry point: Phase01PlayValidation.Begin() via MCP; it stops itself and writes a result JSON. The temporary test class is compiled only in Editor.

Test build: NeuroForge > Phase 01 > Build Quest Test APK, or MCP build with explicit scenes=[Assets/_NeuroForge/Scenes/NeuroForge_XRTest.unity]. Output Builds/Android/NeuroForge-Phase01-XRTest.apk. Production EditorBuildSettings must remain Main-only. Do not regenerate the scene or launch a duplicate build during validation.

No final laboratory, missions, NOVA dialogue, audio or ML implementation is authorized. Stop before Phase 02.

The final APK has been verified, installed and launched through ADB on Quest 2. Automated results are 17/17 geometry and 30/30 Play Mode checks. Physical confirmation is still required; use steps 2–8 above in the running app. No new build is needed for manual testing unless a defect requires a code change.

Control distinction: a PC keyboard does not drive the standalone Quest APK. Walk with the LEFT Quest thumbstick. WASD is for the Unity desktop simulator: open XRTest, enter Play Mode and click the Game view so keyboard input is routed to it. Input System uses physical key positions: these are ZQSD on a French AZERTY keyboard. Cube grabbing has been user-confirmed; physical navigation and the remaining headset checks are still pending.

UPDATED USER RESULT: cube grabbing works; Quest LEFT-thumbstick locomotion fails. Hardware is now unavailable after class. Follow Quest-Diagnostics.md next; the diagnostic APK is not a verified fix. Keep navigation marked FAILED until the device issue is resolved and retested.
