# Desktop simulator controls

1. Open Assets/_NeuroForge/Scenes/NeuroForge_XRTest.unity, enter Play Mode, then click the Game view. No headset is required. Stop Play Mode before changing or saving the scene.
2. Use the printed movement keys for your keyboard:

| Action | QWERTY | French AZERTY |
| --- | --- | --- |
| Walk forward / left / backward / right | W / A / S / D | Z / Q / S / D |
| Snap left / right | Q / E | A / E |
| Aim teleport | T | T |
| Simulate grip | G | G |

These are physical key positions handled by Input System. Walking speed is 1.5 m/s; snap turning is 30 degrees. Walking moves the collision capsule, not the tracked camera.

3. Look: hold RIGHT mouse and move the mouse in Rotate mode (the default). R toggles Rotate/Translate. If you previously used Translate to position a hand, press R again before mouse look.
4. Hands: hold LEFT SHIFT to manipulate the left controller, or SPACE for the right. In Translate mode, mouse motion positions the hand sideways/up/down and the mouse wheel adjusts depth; in Rotate mode it aims the hand/ray. Release the modifier to stop manipulating that hand.
5. Direct grab: move a selected hand close enough to overlap a colored cube; hold G while keeping Shift/Space held. To release, release G first while still selecting that hand, then release Shift/Space.
6. Ray grab: select a hand, rotate it to aim the normal ray at a cube and hold G. Release G to drop. Rays stop at solid walls/doors; maximum distance is 5 m.
7. Socket: move a cube into the turquoise socket and release. To remove it, place a hand at the socket, hold G, move the hand away, then release G. The cube should transfer from socket to hand.
8. UI: walk within ray range of the instruction panel. Hold Space, aim the right ray at the door button and LEFT-click/release. The button changes LOCKED/OPEN and the door collider follows that state.
9. Teleport: hold T, aim the right teleport ray at a turquoise anchor (Space + mouse in Rotate mode), LEFT-click and release while still holding T. Release T after the request. Only clear, supported, unoccupied anchors are valid; locked boundaries block teleportation. Walking resumes when T is released.

Optional stick simulation uses arrow keys while Shift/Space selects a controller. Release arrows before releasing the modifier to recenter the simulated stick. WASD/ZQSD remains the primary desktop walking method. Tab cycles devices and Escape stops manipulation. Keyboard XYZ device translation has been removed, so walking keys cannot also translate the simulated head.

The stock help overlay is disabled because it assumes bindings that this project deliberately removed. This document and the world-space panel describe the active controls.

Quest controls and development diagnostics are preserved, but hardware testing is deferred. Do not request connection or deployment until the user explicitly confirms hardware availability.
