# **Phase 02 scene inventory**

Measured by **Phase02Inventory.Export()** in the saved Main scene, including inactive objects and the reusable XR rig. [Scene-Inventory.json](Scene-Inventory.json) is the machine-readable inventory; [Adapted-Meshes.csv](Adapted-Meshes.csv) records each adapted prefab.

| Item | Recorded value |
|---|---:|
| GameObjects | **558** |
| Renderers, including all LODs and text | **420** |
| Renderers with highest LOD selected | **413** |
| Highest-LOD scene triangles | **271,760** |
| Triangles across all loaded LOD meshes | **326,112** |
| Unique renderer materials | **41** |
| Unique sampled textures, including TMP atlas | **7**, all **1024 × 1024** |
| Colliders / mesh colliders | **123 / 0** |
| Rigidbodies / grabbable props | **6 / 6** |
| Cartridge sockets / teleport pads | **1 / 7** |
| Lights / realtime shadow lights | **1 / 0** |
| World-space UI canvases | **1**, Editor-only preview |
| Bold TMP labels | **96** |
| Missing scene scripts | **0** |

These are geometry/resource counts, **not draw calls, memory measurements or FPS**. Both LOD meshes can remain loaded while only one renders. Text geometry is included after TMP mesh generation. Runtime preview labels can change their mesh count slightly. Screen-space comfort fade and inherited XR effects are retained; the environment adds no transparent glass, reflections, bloom or extra realtime lights.

| Hero asset | Original triangles | Near derivative | Distant derivative |
|---|---:|---:|---:|
| NOVA | 124,648 | 26,187 | 6,823 |
| Cartridge | 64,578 | 13,436 | 4,269 |
| Reader | 62,428 | 24,943 | 7,975 |
| Scanner | 86,956 | 28,731 | 7,798 |
| EDA Table | 86,412 | 20,648 | 6,176 |
| Sorting Machine | 126,550 | 28,091 | 7,514 |
| Brain | 87,000 | 53,824 | 13,797 |

The seven near derivatives total **195,860 triangles**, versus **638,572** original triangles, a reduction of approximately **69%**. Low-poly plants, console, trophy and desk retain their existing mesh quality. The brain remains the largest near mesh and is a candidate for later manual retopology.

**Remaining performance work:** profile actual Quest CPU/GPU timings, draw calls, overdraw and thermal behavior when hardware becomes available; assess static batching/occlusion and manual mesh cleanup using those measurements. Wall occlusion alone does not establish rendering cost. The many simple trim/label objects are a deliberate maintainable construction baseline, not a final mobile performance certification. **72 FPS remains an unmeasured target.**
