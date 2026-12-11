# White walls and color accuracy — 11 December 2026

**PASS — Desktop rendering and targeted regressions. Physical Quest validation is deferred.**

All **48 architectural wall faces, overlays and doorway wall sections across seven rooms** now use one opaque, pure-white material. Floors, ceilings, decorative trims, columns, furniture and machines retain their original materials. Main is saved outside Play Mode.

## Cause and correction

URP/Lit Base Color is an albedo, not the final displayed color: illumination changed its brightness and hue. A nominal white test surface rendered as **RGB (221, 229, 226)** beside an unlit white image at **(255, 255, 255)**. Flat ambient lighting was green-tinted `(0.58, 0.63, 0.61)`. Some visible wall overlays also retained mint/yellow/off-white materials independently of the underlying wall. Editing an underlying wall alone could therefore leave a colored overlay visible. Original wall materials also had other uses, so changing those assets would affect props.

Created **Assets/_NeuroForge/Materials/Architecture/SharedWallColor.mat**, using the installed **Universal Render Pipeline/Unlit** shader, opaque surface, no texture and Base Map color `#FFFFFF`. Only the 48 wall renderer assignments changed. This deliberately gives walls predictable flat color; furniture and machinery retain Lit depth and shading.

Ambient color is now neutral `(0.617926, 0.617926, 0.617926)`, preserving the original encoded RGB weighted luminance without raising light intensity. Directional light remains white, intensity **0.85**, shadows None; ambient intensity remains **1**. This neutralizes ambient hue on Lit objects without changing their material colors.

## Rendering and illustration audit

- URP, **Linear** color space, pipeline HDR off and **4× MSAA** retained. Main camera allows HDR/MSAA but pipeline HDR remains off; stereo target Both retained. No camera additional-data component exists, so URP defaults apply; this does not establish that XR is disabled.
- No volumes, tone mapping, exposure/color grading, renderer features/AO or fog were active. No baked lightmaps or realtime GI were present. Existing skybox and GI flags are unchanged. Increasing lights or switching to Gamma was unnecessary.
- Educational graphics already used **UI/Default**, white graphic tint and sRGB textures, with preserved proportions, mipmaps and existing Android compression settings. Their original files/import settings are unchanged. Literal white pixels now match white walls; intentional cream/pastel artwork and frames retain their colors.
- No Unity/package upgrades, new dependencies, runtime overrides or gameplay changes.

## Measured results

Temporary reference surfaces used the actual shared wall material and UI image path under Main's lighting. Measurements rendered through the actual Main camera and actual Scene View camera into an sRGB target, restoring poses and camera settings afterward. Play Mode used Main's XR camera configuration with a mono offscreen target; this is **not physical stereo/headset validation**.

| Selected color | Game camera, Edit and Play | Scene View |
|---|---|---|
| White `#FFFFFF` | 255, 255, 255 | Within 1/255 |
| Mint `#B5D8C8` | 181, 216, 200 | Within 1/255 |
| Pink `#F5B8CC` | 245, 184, 204 | Exact |
| Yellow `#FFD54F` | 255, 213, 79 | Within 1/255 |
| Blue `#4285F4` | 66, 133, 244 | Within 1/255 |

The wall and reference image matched each other in both cameras. A literal white patch from the supplied Missing Values illustration also matched the wall: **255/255/255** in Main Edit/Play and **254/254/254** in Scene View. All test colors were restored to white.

**106 targeted checks passed:** 12 Editor pixel comparisons, 6 Play pixel comparisons, 8 static checks, 23 circulation/collision checks and 57 Room 03 row/interaction regression checks. The deliberately failing before-correction measurements are diagnostic evidence, not current failures. Seven room screenshots are included; Room 02 and Room 03 captures were visually inspected.

Preservation checks confirm **3,019 protected scene blocks unchanged** and **2,573 existing Assets/Packages/ProjectSettings files unchanged**, excluding the intentionally edited Main scene. This includes original models, textures, materials, runtime scripts, data and XR/URP settings. No missing scripts were found. Native keyboard/mouse are enabled and no validation devices remain. Console contains no errors; the pre-existing XR `StopSubsystems without an initialized manager` warning remains.

## Change the wall color yourself

Outside Play Mode, select **Assets/_NeuroForge/Materials/Architecture/SharedWallColor.mat**. Click the **Base Map color square**, choose the desired HEX color and save. All 48 assigned wall surfaces update together; no lighting compensation is required with the present rendering configuration. This does not recolor furniture or illustrations. The explicit **NeuroForge → Rendering → Apply shared white walls** authoring command resets the material to white; do not invoke it when retaining a custom color.

## Files and backup

Exact delivery files are listed in **Files.txt**. Production changes: Main scene material assignments/ambient color, the shared material and metadata, and the Editor-only `WallColorAccuracy.cs` authoring/measurement helper. Documentation and AGENTS.md record evidence and scope. The user's previously unsaved Main/Mint material edits were preserved first in baseline commit **ea0e467**.

Verified pre-change source/history/APK backup: `C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\Wpre-1211`.

Final backup destination: `C:\Users\pc dell\Documents\MTI\Base TI\NFBackups\WhiteWalls-1211`. Its **Backup-Verification.json** records source SHA-256 checks, historical APK hashes and the verified Git bundle/commit. See the delivery response for completed backup verification.

## Remaining manual validation

See **Manual-Validation.md**. User visual approval is pending. Physical Quest white balance, stereo readability, display response, comfort and performance remain untested; hardware is unavailable. No new Android APK was built, and historical APKs do not contain this correction. This task does not implement EDA or other new missions.
