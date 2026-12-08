# Phase 01 controls

Quest 2: left stick moves at 1.5 m/s relative to head direction; right stick snaps 30 degrees with 0.3 s debounce; grip grabs/releases; trigger activates/UI-selects. Hold right B to aim teleport; press trigger while holding B to request an anchor. Release B to return to normal ray. Movement and turning pause during teleport aim. Teleport requires clear sight and an empty landing capsule. Walls and the locked door block both rays and access.

Desktop Editor: open NeuroForge_XRTest and enter Play Mode. WASD moves the Character Controller body; Q/E snaps 30 degrees. Right mouse + mouse movement rotates the simulated head. Hold left Shift to manipulate left controller or Space for right; G is grip; left mouse is trigger/UI select. R toggles simulator rotate/translate mouse mode; Tab cycles simulated devices; Escape stops manipulation. Hold T to aim teleport and click left mouse to confirm. Arrow keys simulate the selected controller stick; use WASD for ordinary body movement. Backslash toggles cursor lock. Simulator UI explains remaining standard sample controls.

WASD and Q/E were removed from simulator device-translation and stick bindings to avoid duplicate movement/turning. The simulator root is tagged EditorOnly and is stripped from Android builds. Physical tracking is never forced backward; geometry penetration fades to black until the user physically retreats. Never use a real wall as a test obstacle.

Comfort: prefab moveSpeed 1.5 m/s, snap turn 30 degrees, 0.3 s debounce; tune down if needed. No continuous turn, flying, grab locomotion or climbing is enabled. Optional sample tunneling vignette remains available. These settings are not evidence of comfortable use until tested by the user.
