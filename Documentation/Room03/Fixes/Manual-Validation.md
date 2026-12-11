# Room 03 fixes — quick retest

**Editor validation is automated. Physical headset/controller comfort and readability still need human testing when hardware is available.**

1. Open **NeuroForge_Main**, press **Play** and click **Game**. Complete Welcome and Data Import as usual.
2. Walk with **WASD / ZQSD**, look with **right mouse**. Hold **Space** for the right simulated controller. Use **R** and mouse/wheel for controller translation/rotation. Hold **G** to grab; release **G before Space**. UI buttons use the simulated trigger / **left mouse**.
3. Aim at a row's larger **ROW** tab from a comfortable distance and grab. The whole record should smoothly shrink and come close to the controller. Its three values and index must stay together and readable. Move the controller toward a valid recycler; the row should not collide with furniture or fall while held.
4. A compatible bin lights up when the record enters its generous drop zone. Release there: it should align, feed into the bin and update the real dataset **once**. Test the optional incomplete-row bin, duplicate recycler and impossible-hours recycler across fresh Play sessions.
5. Release a valid row outside the drop zone, or try an incorrect row at a recycler. It must return automatically at its **exact original scale and position**, retaining its data and allowing another grab. Repeat this several times. A returning row must not be recycled accidentally as it passes a bin.
6. At Missing Values, insert the None cube and press the new **purple MEDIAN** button. Return the corrected **3** to its cell, then complete Format Conversion. Median creates **two duplicate pairs**: remove one row from each, then remove the 60-hours row. Final dataset: **9 rows**. Mean still computes **41/11**, displayed **3.73**, and finishes with **10**; dropping the incomplete row finishes with **9**.
7. Inspect all **five illustrations**, the median model, dynamic badges/feedback and correct Python overlays. The pictures are illustrative examples, not the live dataset. The outlier station must show the actual **0–24 hours/day** rule; unusual values are not automatically errors.
8. Check that player walking still stops at tables, the DataFrame support, bookshelf, walls and closed doors. Stop Play when finished.

**Inspector tuning:** on **Data Cleaning Experience → Row Interaction**, adjust Controller Distance, Held Scale, Approach Duration, Return Duration, Release Grace and Recycle Duration. Each **RowInsertionZone → CleaningSocket → Row Drop Half Extents** controls its forgiving release box in world metres. Change these in Edit Mode to save them. Defaults are listed in `Report.md`.

Report any remaining issue with the row ID, station, hand, grab method and whether the problem happened while holding or after release. No Unity upgrade, package, ADB setup or additional Inspector binding is required.
