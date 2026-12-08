# Desktop validation checklist

Automated status: PASS, 79/79 checks across three suites. See Phase01-Report.md for evidence and limits. Quest hardware validation is deferred and is not required for Phase 02 construction readiness.

1. Open NeuroForge_XRTest, enter Play Mode and click the Game view. Follow Controls.md: WASD on QWERTY or ZQSD on AZERTY; Q/E or A/E snap; right mouse for look in Rotate mode.
2. Walk forward, backward and sideways. Approach all four walls, corners, corridor sides, table and the locked orange door. The body must stop at solids and remain on the floor. Movement must not translate the camera independently of the body.
3. Aim a controller ray at the door button and click the trigger (left mouse). Confirm LOCKED/OPEN text feedback. Walk through when open; relock after leaving the opening. The door must not close through a capsule standing in its opening.
4. For each hand (Shift/Space), direct-grab and ray-grab a cube with G, release it, insert it in the socket and remove it. Try selecting through a locked door/wall; it must be rejected.
5. Hold T and use the right ray/left click to request a visible turquoise anchor. Test a closed-door boundary and an obstructed destination; both must reject. Release T and confirm continuous walking resumes.
6. The view should fade if the simulated tracked head penetrates a wall and recover when it retreats. Do not use physical walls for testing. The automated head-pose fixture covers overlap, crossing completely past a wall and recovery without forced head repositioning.
7. Read the world-space instructions and door label. Both have been checked for TMP overflow. Report any visual issue at your Editor resolution.
8. Stop Play Mode. Main must remain the sole production build scene. The builder test APK menu supplies XRTest explicitly and writes a separate DesktopFinal APK; it does not overwrite historical APKs.

Repeat automated checks through MCP:

- Outside Play Mode: Phase01Validation.RunGeometry().
- Phase01PlayValidation.BeginDesktop(): input-driven desktop suite, including synthetic QWERTY/AZERTY, mouse, grip/trigger, UI, teleport and held-key collisions.
- Phase01PlayValidation.Begin(): existing locomotion/head-safety regression suite.

The suites stop Play Mode and write their JSON results into Documentation/Phase01. Do not start another suite during an active test or build.

Separate statuses:

- Desktop: PASS (automated); this checklist enables independent manual review.
- Android build: PASS; DesktopFinal APK is signed and contains XRTest. It has not been deployed.
- Physical Quest: DEFERRED. Historical left-stick failure remains unconfirmed in cause; no hardware fix, headset comfort or 72 FPS result is claimed. Only revisit Quest-Diagnostics.md after explicit confirmation that hardware is available.

Technically ready for Phase 02 scene construction under the updated policy. Wait for explicit approval; no final lab/model placement is authorized yet.
