# **Explore NeuroForge VR**

**Current Welcome experience:** automatic all-room preview and F8 are now disabled for the finalized introduction. Start Adventure unlocks only Data Import. Use [Welcome controls and review](../Welcome/Manual-Validation.md). The preview instructions below describe the earlier Phase 02 construction snapshot.

Open **Assets/_NeuroForge/Scenes/NeuroForge_Main.unity**. Use **NeuroForge → Phase 02 → Explore Main in Play Mode**, or press Unity's **Play** button. Click the **Game** view so it receives input.

**All seven rooms open automatically in Editor Play Mode.** Follow the floor arrows and numbered room signs. Press **F8** to close the six progression doors; press **F8** again to explore. The mint **EDITOR PREVIEW** button in Welcome does the same through the XR UI ray.

The preview objects are tagged **EditorOnly**, and bypass code is guarded by **UNITY_EDITOR**. They are excluded from player builds. Production doors start locked; future mission unlocking is deliberately unfinished.

| Action | QWERTY | French AZERTY |
|---|---|---|
| Walk continuously | **W A S D** | **Z Q S D** |
| Snap turn | **Q / E** | **A / E** |
| Look around | **Hold right mouse and move mouse**, in Rotate mode | Same |
| Manipulate left / right simulated hand | **Hold left Shift / Space** | Same |
| Move selected hand | **Mouse motion / wheel**, in Translate mode | Same |
| Switch Translate / Rotate mode | **R** | Same |
| Grab / release | Hold the hand modifier and **G**; release **G** before the modifier | Same |
| UI trigger | Aim right-hand ray, hold **Space**, click **left mouse** | Same |
| Optional teleport | Hold **T**, aim at a colored floor pad, click and release **left mouse**, then release **T** | Same |
| Simulate thumbstick | Hold hand modifier, use **arrow keys**; release arrows before modifier | Same |
| All-room preview | **F8** | Same |

Movement uses physical keyboard slots: the same keys print WASD on QWERTY and ZQSD on French AZERTY. The simulator's conflicting keyboard XYZ movement is unbound. Walking moves the collision capsule; it does not translate the tracked camera.

For a grab, first move the simulated hand near the cartridge, or aim its ray at the cartridge. The blue/violet cartridge is on the **Import workbench**. Hold **G** to carry it to the mint reader tray; release it in the socket. The display changes to **CARTRIDGE READY**. Grab it again to remove it. The small **NaN / 7.2 / 12** blocks in Cleaning are also grabbable.

The **Start Adventure**, **Start Split** and **Train Model** station controls mark future implementation locations. They do not run missions or ML algorithms in Phase 02. Charts are editable scene placeholders, counters are **--**, and the brain is a visual learning metaphor for a future logistic regression activity.

If controls seem stuck, release **G**, arrows and mouse buttons while still holding the hand modifier, then release the modifier. Stop and restart Play Mode to reset the simulator. Do not save scene changes made during Play Mode. **Stop Play Mode when finished.**

**Input recovery correction:** an interrupted automated test previously left its virtual keyboard/mouse active and the real devices disabled. Test teardown now restores input even when stopped early; the Editor also removes orphaned validation devices before Play. Click inside the **Game** view and keep the pointer there while holding **right mouse** to look. This correction changes Editor test infrastructure only; Quest bindings and the player safety code are unchanged.

**Quest hardware is unavailable.** These instructions describe the desktop simulator; physical controller behavior, comfort and frame rate remain deferred.
