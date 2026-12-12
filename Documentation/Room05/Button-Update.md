# Visible Split Data button

The supplied **Assets/_NeuroForge/UI/Split-Data-Button.png** now appears on the machine's lower front. The existing DataSplitControl and Button are retained; their visible Image is the clickable target. The image preserves its aspect ratio, transparency and original colors. The control is centred, faces forward and remains outside the machine's existing safety collider.

The completion action, prerequisites, counters and datasets are unchanged. The runtime prompt now says **All rows placed! Press Split Data.** Final manual instructions have been updated accordingly.

**Checked in Editor:** no compilation errors; graphic visible; aspect ratio preserved; click target is that same Image; original split experience still assigned; Main saved and reopened outside Play Mode. See `Button-Update.json` and `Screenshots/Room05-Button-Update.png`.

**Not run:** final click/interaction or headset tests, as requested. Aim at the visible **Split Data** artwork and press the controller trigger (simulator: hold Space, then left-click/release). Existing prerequisites still apply.

Modified: Main's button object, `Room05Integration.cs` (targeted artwork application), `DataSplitExperience.cs` (prompt), the supplied PNG's import metadata, and documentation. Original PNG bytes are preserved. Other concurrent Editor changes and newly added Training assets are retained separately; they are not part of this button change.

Baseline **85ddf0c** preserves the supplied artwork and saved authored scene. The verified source/Git/history/APK backup is **C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\R05-Btn-1212**. Its `Backup-Verification.json` records the final commit and file hashes. No Room 06 implementation or final Play Mode test was performed.
