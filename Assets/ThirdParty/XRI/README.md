# Imported XR Interaction Toolkit samples

Source: installed com.unity.xr.interaction.toolkit 2.6.4 Samples~/Starter Assets and Samples~/XR Device Simulator. Original package version was retained; no new dependency was installed. Unity sample source/license headers remain with the files.

Local simulator binding changes: removed keyboard XYZ tracked-device translation; remapped primary controller axis from WASD to arrow keys; removed Q/E and mouse side-button resting-hand axis bindings; removed T toggle-left manipulation. WASD and Q/E belong exclusively to the NeuroForge collision-aware body movement and snap turn. T is teleport aim. Hold Shift/Space to manipulate left/right controllers; right mouse manipulates head rotation.

The application reuses sample rig component wiring but saves its own prefab in Assets/_NeuroForge/Prefabs. Original vendor prefabs are preserved.
