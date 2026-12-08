# **Asset selection and compatibility**

All original models, textures, materials and **.meta** files remain under **Assets/_NeuroForge/Models**. Derivatives live separately under **Prefabs/Laboratory** and **Materials/Laboratory**. The source audit is [Asset-Audit.json](Asset-Audit.json). Compare [original alternatives](AssetPreviews/Comparison.png) with [adapted assets](AssetPreviews/Adapted-Comparison.png).

| Source | Decision and use |
|---|---|
| **NOVA** | Friendly robot in Welcome; normalized to 1.45 m maximum dimension, turned to face the arriving player. |
| **Lab-Desk** | Welcome reception desk; preserves recognizable imported shape. |
| **data-cartridge / Data-Reader** | Import's grabbable cartridge and physical socket station; separate native tray exposes a usable dock without cutting the closed imported reader mesh. |
| **data-scanner / trash** | Cleaning scanner and open recycler. Recycler has separate simple bottom and four wall colliders, allowing blocks to enter. |
| **eda-table** | EDA centerpiece with separately editable native bars and scatter points. Shifted away from the north exit after circulation tests caught obstruction. |
| **Data-Sorting-Machine** | Split centerpiece; separate bins, ramps, tray, ratio and control location prepare future behavior without implementing sorting logic. |
| **brain** | Pink/blue brain in an open native chamber; maximum dimension 0.8 m. Explicitly a learning metaphor, not a neural-network model. |
| **brain-in-a-jar / jar-brain** | Rejected for this scene: opaque enclosing geometry hides the brain; jar-brain's wood/bronze appearance conflicts with the friendly cream/mint palette. Original models are retained. |
| **LowPolySciFiLabPack lab_table / console** | Lightweight adapted alternative table and Training console. |
| **pack-robot** | Duplicates the low-poly sci-fi models; retained but no duplicate geometry selected. |
| **plant1 / plant4** | Two shared low-poly plant variants soften room corners. |
| **trophy** | Evaluation completion location, recolored yellow through a derivative material. |
| **Lab Equipment / pack-laboratory / other plants** | Retained alternatives. Whole-scene laboratory pack is less suitable for the modular room layout; no destructive conversion or deletion. |

**Compatibility changes are non-destructive.** Original materials already referenced URP/Lit, but many did not retain their base texture mapping. Derivative materials recover matching Meshy PNG maps, reduce copies to a maximum of **1024 × 1024**, use low metallic/smoothness values and avoid transparent glass. No new renderer, XR framework or package was added.

High-density originals include NOVA **124,648**, Sorting Machine **126,550**, Scanner **86,956**, EDA table **86,412**, Brain **87,000**, Cartridge **64,578** and Reader **62,428** source triangles. Each source above 30,000 triangles receives separate near/distant vertex-cluster mesh assets and an LODGroup; original mesh files are unchanged. UV-cell separation reduces atlas seam joins. This is a pragmatic first reduction, not a professionally retopologized mesh; thin features and texture distortion need later headset visual review. The exact derivative counts are recorded in **Adapted-Meshes.csv**.

All furniture uses simple primitive colliders. No imported triangle-mesh collision is required for player movement. World-space UI is limited; visual station controls are prepared placeholders. One realtime directional light has shadows disabled; ceiling strips are emissive meshes. No claim of 72 FPS is made.

**Licensing:** LowPolySciFiLabPack's included LICENSE permits project use/modification and forbids standalone redistribution and ML training. No verified licensing/provenance evidence was found locally for the remaining downloaded/Meshy assets. Local construction and preservation do not establish redistribution rights; verify provenance before publishing. No remote publication was performed.
