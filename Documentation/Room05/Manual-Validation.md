# Your Room 05 final checks

**These checks have not been run for you.** Use a fresh Play session for each Cleaning strategy you want to verify. No Quest connection is required.

1. Open **NeuroForge_Main**, press Play and click Game View. Walk with **WASD / ZQSD**; hold **right mouse** to look. Complete Welcome, Data Import, Cleaning and EDA. Opening preview doors does not create a cleaned dataset or bypass the data gate.
2. Enter **Room 05**. The side tray should contain exactly the actual surviving records, with no 60-hour row and no resurrected duplicates. For a mean-imputed session, the surviving missing-value row should display **3.73** absences, preserving **41/11** internally. Median/drop sessions contain the actual choices you made, including which duplicate record ID survived.
3. For the simulator's controller ray, hold **Space** (right hand) or **Left Shift** (left hand), then hold left mouse on a row. Keep the hand modifier held while releasing the mouse above a box. The entire tray, index and three value cubes should travel together. Release the modifier afterward. Use the existing simulator controls to aim; **R** toggles simulator rotation mode if needed.
4. Drop rows above the turquoise Train Box and purple Test Box. Counters should change independently; rows should snap and settle without jitter. View/retrieve stacked rows from above the open box. Try grabbing with either hand and with direct/ray selection as available in your simulator setup.
5. Before finishing, move a row from one box to the other while space is available, then return one to the source tray. Both counters must update. Returning a row to its own full box is allowed. Trying to add a different row to a full box must fail safely and return it to its last valid location.
6. Drop a row away from every valid zone. It should return safely instead of being lost. An unrelated object must not increment either counter. No record may appear in both sets.
7. Press the visible **Split Data** button on the sorter's lower front before all rows are placed: the Training door must remain locked. Also try finishing while still holding a row. Aim at the supplied button artwork and press the trigger (simulator: hold Space for the right hand, then left-click/release).
8. Assign every row and release it. Press **Split Data**. The Training door should now open, the success status should update, and finalized rows should no longer be editable.

| Fresh Cleaning path | Expected actual source size | Train / Test |
|---|---:|---:|
| Mean imputation, then finish Cleaning/EDA | 10 | 7 / 3 |
| Median imputation, remove all duplicates, then finish EDA | 9 | 6 / 3 |
| Drop the incomplete row, then finish Cleaning/EDA | 9 | 6 / 3 |

The percentages on the boxes are **targets**: 6/9 and 3/9 are not exactly 70/30.

For precise evidence, while still in Play Mode choose **NeuroForge → Room 05 → Export my manual split result**. Open the resulting **Documentation/Room05/Manual-Result-YYYYMMDD-HHMMSS.json**. Verify every cleaned ID occurs once across Train and Test, no overlap, correct capacities and unchanged fractional values. After final confirmation, `published` should be true and `trainingDoorLocked` false. Exporting only records your current result; it does not run a test or change assignments.

Check that earlier Cleaning row grabs and EDA still behave as expected. Stop Play when finished. Report what passed and any failure; untested items will remain pending. **Do not rerun the Room 05 integration command over manual scene edits.**
