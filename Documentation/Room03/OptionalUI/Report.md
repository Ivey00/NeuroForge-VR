# Cleaning room — optional text panels

**Cause:** the Console reported `NullReferenceException` in `CleaningExperience.Refresh`, called by `Awake`. Manually deleted mission-status labels still occupied their serialized array slots. The script dereferenced those slots unconditionally. Two status labels and two Python panels were removed in the authored room.

**Correction:** instruction, code, progress, status and completion text is now optional. Missing entries, null arrays and short arrays are handled independently. Dataset updates, button availability, mission progression, publishing and unlocking EDA continue without those panels. Remaining mission slots keep their original indices; references are not compacted or reassigned. No deleted panels are recreated. The existing four-station mission order and educational calculations are unchanged.

**Text:** surviving runtime prompts now use short action-led language: “A number is missing!”, “Spot the comma!”, “Slide it into INPUT!” and “No more double trouble!” Instructions still identify the correct cube, station and return action. Duplicate counts remain dynamic. The success message describes the user's actual row count and chosen missing-value strategy. Existing bold typography, panel styling, supplied illustrations and code content are retained; no new signs, dialogue or voice clips were added.

The user's scene edits were explicitly saved first and preserved in baseline commit **e7eb343**. No builder or layout-restoration command was run. Production changes are limited to **CleaningExperience.cs**. The existing **Room03PlayValidation.cs** adds a Play-only missing-panel fixture; **Room03Validation.cs** recognizes optional authored labels.

## Validation

**96/96 checks passed:** authored mean path 29, median with optional references removed 32, authored drop path 24, saved-room static checks 11. No Console errors occurred. The authored scene's missing labels are exercised by the mean and drop paths. The median fixture clears all optional text references and supplies a short status array before exercising the full interaction path. These are Editor Play Mode/XRI tests with synthetic input and pose fixtures, not physical headset tests. Text-fit checks passed; the Missing Values station capture was visually reviewed. Wording remains bold inside the existing panels.

Main was saved outside Play Mode. Native keyboard/mouse are enabled; no validation devices remain. The Main scene is unchanged from the user's saved baseline; only the three listed C# files change under Assets. Original models, textures, materials, data, XR settings and other rooms are preserved. Historical test reports/screenshots are retained; current-run evidence lives here.

External backup destination: **C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\CleanUI-1211**. The backup includes original assets, source, documentation, Git history (including the manual-edit baseline) and existing APKs. Its **Backup-Verification.json** records source/APK SHA-256 checks and Git bundle verification; completed verification is reported in the delivery response.

Human visual approval of the wording remains pending. Physical Quest testing is deferred because the headset is unavailable. No Android build or EDA mission implementation is part of this fix.

## Manual check

Press **Play**, click Game View, and wait several seconds. Startup should remain error-free. Use **WASD/ZQSD**, holding **right mouse** to look. Complete Data Import to activate cleaning, then try a missing-value strategy and return the corrected cube. Removed panels should remain absent; remaining prompts should update with the action. Stop Play before editing. Deleting further optional text panels should no longer break progression.
