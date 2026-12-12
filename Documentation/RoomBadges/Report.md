# Supplied room badges — 12 December 2026

**Implemented:** seven room headers and twelve directional doorway signs use the supplied numbered PNG badges from **Assets/_NeuroForge/UI**. Old title objects are preserved but inactive. Existing Import/Cleaning badge locations are reused; Welcome's new badge sits beside its roadmap. New doorway badges fit above the existing lock indicators. No supplied image is generated or repainted by this change.

| Room | Visible supplied artwork |
|---|---|
| 01 | Welcome |
| 02 | Data Import |
| 03 | Data Cleaning |
| 04 | EDA |
| 05 | Data Split — user's updated image |
| 06 | Model Training — user's updated image |
| 07 | Prediction |

Some French filenames retain older descriptions; signs use the actual numbered artwork. Room 07 retains its existing evaluation/prediction placeholder contents and internal stage identity. Sign replacement does not reorder lessons, implement future missions or change data/progression logic. Branding, activity instructions, numerical floor markers and LOCKED/OPEN feedback remain.

**Rendering:** original aspect ratios, white tint and the existing **NeuroForge/UI/Imported Badge** material preserve the artwork and its matte/alpha treatment. World-space canvases have no new raycasters; badge graphics have raycast targeting disabled and no colliders. Original image import settings and source pixels remain intact. The user updated badges 05 and 06 during this task; those latest files are preserved in the delivery commit.

**Validation:** 19/19 sign inspections pass aspect ratio, white tint, decorative ray behavior, collider absence and shader checks. All **349 existing protected interaction/physics components** serialize identically before and after. Play Mode confirms 19 visible badges, zero visible original title labels, six locked doors with assigned indicators, enabled native keyboard/mouse and no Console errors. Seven room header screenshots plus a doorway screenshot are included; Welcome and Door 07 previews were visually inspected. These are Editor checks and a startup smoke test, not a fresh full interaction regression or physical headset review.

**Files:** Main scene; Editor-only **RoomBadgeSigns.cs** and metadata; the user's updated badge 05/06 PNGs; this documentation and AGENTS.md. During the task the user renamed badge 06 to **Badge 06 model training.png**. Its matching `.meta` was moved to the new name, retaining GUID **b2ff4648920b63f4181b44234e533533**; sign references were rechecked after refresh. Initial user edits, illustrations and new badges were preserved in baseline **c821e87**. No runtime scripts, layouts, models, materials, mission algorithms or XR settings are modified by the authoring helper. It is explicitly invoked and never runs automatically.

Main is saved outside Play Mode. Human visual approval and physical headset readability remain pending. No Android build was requested.

External backup: **C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\Badges-1212**. Its **Backup-Verification.json** records source/APK SHA-256 checks, Git bundle verification and commit. Existing APKs are historical and do not contain this sign update.
