# Manual headset validation — Phase 00 only

Status: PARTIAL PASS. Build, APK checks and Quest 2 installation passed. Launch was blocked by the Quest controllers-required dialog; controllers are currently unavailable.

1. Charge/wake both Quest controllers and wear the headset in a safe, stationary position. Keep the USB cable connected and accept USB debugging if prompted again.
2. Open NeuroForge VR from the headset's installed/unknown-source apps list, or run the PowerShell commands below from this project folder. Accept the controllers-required prompt once controllers are available.
3. Confirm the app actually opens and remains visible without a crash. Expect only the minimal camera scene/skybox, with no rooms, buttons, controller models or locomotion. There is no XR rig yet; head tracking is not certified by this phase. Check that both eyes receive a coherent image; stop if uncomfortable.
4. Leave it open briefly, then use the Quest system menu to exit. Note black frames, flicker, rendering differences or crashes and report what you saw. Do not treat this as a 72 FPS or navigation test.
5. Record the result and collect startup logs after a real app launch. Only then update the hardware validation status. Phase 01 still requires explicit approval.

```powershell
$adb = 'C:\Program Files\Unity\Hub\Editor\2022.3.62f2\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe'
& $adb devices -l
& $adb shell am start -W -n com.neuroforge.vr/com.unity3d.player.UnityPlayerActivity
& $adb shell pidof com.neuroforge.vr
& $adb logcat -d -t 1000 Unity:I AndroidRuntime:E '*:S'
```

If multiple ADB devices are attached, add `-s <Quest serial>` before each command. A successful am start request alone does not prove the app opened: Quest may show a system dialog instead. The APK is already installed; rebuilding is unnecessary for these checks.

OpenXR alignment: this Quest 2 was verified as Android 14, API 34, 4096-byte pages. Its 4 KB pages do not require 16 KB alignment. Other device/firmware configurations need their own checks.

PoseControl and StickControl warnings were reviewed and remain optional. Decide on the migration before Phase 01 action bindings; no dependency or Unity upgrade is needed to complete the current validation.
