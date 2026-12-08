DEFERRED: hardware is unavailable. Do not request connection, deployment or controller tests until the user explicitly confirms availability. These instructions are for that later session only.

# Next-class Quest locomotion investigation

Known failure: the user can grab cubes but LEFT-thumbstick walking fails in the standalone Quest APK. Right-stick turning and remaining hardware checks are unconfirmed. Desktop automated tests passing does not resolve this defect. Do not start Phase 02.

1. Reconnect Quest 2 by USB, wake both controllers, wear it, and accept USB debugging. Keep the cable connected for the test.
2. Install the diagnostics APK and launch it from this project directory:

```powershell
$adb = 'C:\Program Files\Unity\Hub\Editor\2022.3.62f2\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe'
& $adb devices -l
& $adb install -r Builds/Android/NeuroForge-Phase01-XRTest-Diagnostics.apk
& $adb shell am start -W -n com.neuroforge.vr/com.unity3d.player.UnityPlayerActivity
```

3. In the app, release B/teleport aim. Hold the left stick forward for five seconds, sideways for five seconds, then release it. Try the right stick to snap turn and report whether it works. Note whether the image fades to black or whether you are against a virtual obstacle.
4. Capture the development diagnostic lines:

```powershell
& $adb logcat -d -s Unity | Select-String '[NeuroForge locomotion]' -SimpleMatch | Set-Content Documentation/Phase01/Quest-Locomotion-NextClass.log
```

If more than one ADB device is listed, add `-s <Quest serial>` before each command. No log clearing or global device changes are needed.

The log distinguishes raw hardware input from bound action values, disabled/busy providers, safety blocking, teleport mode and capsule state. Use that evidence to choose the smallest fix; do not bypass collisions or disable continuous locomotion. This diagnostics build does not claim the failure is fixed.

After correction, rerun automated tests, rebuild/deploy and confirm left-stick movement against walls/locked door in the headset. Then complete Manual-Validation.md for both hands, socket, UI, teleport, tracking and fade. Record the user's explicit results before changing the status to PASS.
