# Data Cleaning — simple desktop test

**Updated row interaction and illustrations:** use [the fixes retest guide](Fixes/Manual-Validation.md). Whole rows now come near the controller, shrink while held, and return automatically after unsuccessful drops.

**Use Unity Editor and XR Device Simulator. Quest 2 testing is deferred.**

1. Open **NeuroForge_Main**, press **Play**, click inside **Game**. Complete Welcome and import the Excel sheet in Room 02. Enter **03 DATA CLEANING** through the newly opened door.
2. **WASD / ZQSD** walks; hold **right mouse** to look. Hold **Space** to control the right simulated hand; **R** switches movement/rotation. Use mouse/wheel to position it. Hold **G** to grab and release **G before Space** to drop. Aim a ray or touch a cube. Grab a whole record using its separate **ROW** tab beside the index.
3. Follow the yellow station. Only the current operation works; finished badges show a green check.

**Missing value:** grab **None** in record **10**, place it in the repair opening, release G, then aim at **MEAN** or **MEDIAN** and use **left mouse / simulated trigger** on the UI button. The physical button zones also accept XRI selection. Return the corrected cube to its original Absences cell. Alternatively, grab record 10's whole ROW tray and release it over the optional recycler. Choose only one strategy.

**Format:** grab **"8,0"** in record **5**. Release it in the converter's **INPUT**, press **COMMA → DOT**, and collect the numeric **8** from **OUTPUT**. Return it to record 5's Study Hours cell.

**Duplicates:** find matching records, highlighted yellow. Recycle **one whole tray from each matching pair**. Either copy is valid. Mean/drop paths have the (2,6,0) pair. Median also creates a (4,3,1) pair, so remove one of those too. Continue until the station says done.

**Invalid hours:** grab the entire record with **60** study hours and release it over the final recycler. There are only 24 hours in a day in this exercise; an unusual value is not automatically an error.

**Expected:** mean displays **3.73** (internally 41/11) and finishes with **10 rows**; median displays **3** and finishes with **9 rows**; dropping the incomplete row finishes with **9 rows**. Only EDA opens. These are expected outcomes of this practice dataset, not production constants.

Restart Play Mode to try another strategy. Check that incorrect cubes/rows do nothing, a cube cannot be dropped into another record/column, lost items recover, and whole-row grabbing cannot conflict with an independently held cube. Walk against tables, the DataFrame support and walls from several directions. **T + left-mouse trigger/release** retains optional safe teleportation.

Stop Play when finished. **Human review still needed:** comfortable reach, badge/code readability, natural controller use, machine alignment and motion, direct/ray UI aiming and seated/standing usability. No physical Quest result, APK deployment or headset performance is claimed.
