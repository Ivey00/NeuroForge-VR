# Phase 01 validation controls

Quest 2:
- Left stick: head-relative continuous movement, 1.5 m/s.
- Right stick: 30-degree snap turn, 0.3-second debounce.
- Grip: grab / hold; release grip to drop. Test both hands.
- Trigger: UI press and object activation.
- Hold right B: aim optional teleport; press trigger at a visible turquoise anchor, then release B. Movement pauses while aiming and resumes afterward.

Desktop simulator (open NeuroForge_XRTest and enter Play Mode):
- WASD moves the collision-aware body; Q/E snaps it. These keys do not translate tracked devices.
- Right mouse + mouse movement: simulated head look.
- Hold Shift for left controller or Space for right controller; move the mouse to manipulate the chosen controller. R switches mouse rotation/translation.
- G simulates grip; left mouse simulates trigger/UI press.
- T + left click: optional teleport.
- Arrow keys simulate the selected controller stick. Tab cycles devices; Escape stops manipulation; backslash changes cursor lock.

The optional stock simulator help overlay is disabled because it indexes controls from the removed XYZ keyboard bindings. This document and the in-scene instruction panel replace it. The simulator itself remains enabled in Editor and is stripped from the Android build.

The rig never forces the tracked head backward. Virtual wall penetration fades to black and blocks artificial movement; physically retreat to recover. Use an open real play area. Move/snap settings remain configurable on the prefab. 72 FPS and comfort require physical validation.

When testing simulated controller sticks, release the arrow keys while still holding Shift/Space, then release the modifier. This recentres the selected simulated stick before switching devices.
