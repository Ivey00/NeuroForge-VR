# Graph background visibility adjustment

Both white graph backgrounds are saved inactive in Main, leaving wall instructions visible before a graph is requested. Each station also hides its own background in Awake to protect startup behavior if its saved active flag is changed later.

- Distribution reveals its background only after a permitted Study Hours, Absences or Results button action. It stays visible when switching graph views.
- Relationships reveals its background only after a permitted Start action. Repeated Start clicks reuse the existing graph.
- A locked/unavailable station cannot reveal its background. The two machines reveal their backgrounds independently.

Only the two background GameObjects' active flags change in the scene. Positions, colors, rounded corners, chart contents, buttons, instructions, datasets and progression are preserved. The targeted authoring helper now also creates backgrounds inactive; it was not rerun over the scene.

Changed files: `NeuroForge_Main.unity`, `EDAVisual.cs`, `EDADistributionStation.cs`, `EDARelationshipStation.cs`, `Room04Presentation.cs`, this note and its link in the presentation report.

**Verified:** saved scene comparison changes exactly the two background active flags; source review confirms each reveal is after its station availability guard; whitespace validation passes. See `Background-Visibility-Checks.json`.

**Pending:** new Unity compilation, Editor/Play Mode and visual checks. Unity MCP is unavailable in this session; the previous presentation test counts are historical and do not validate this adjustment. No Editor state, native input state or headset result is newly asserted.

Manual check: enter Play; both panels should initially be absent. Complete prerequisites and click one Distribution feature: only its white panel should appear. Press Relationships Start when enabled: its white panel should then appear with the scatter plot. Stop Play afterward.

Local commit and a verified source/history/APK backup preserve this adjustment. External backup: **C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\EDA-BG-1212**; see its `Backup-Verification.json` for hashes and the exact commit.
