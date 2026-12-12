#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

// Test devices survive Play Mode in the Editor Input System. Recover only devices
// owned by these validation suites; never change XR/controller configuration.
[InitializeOnLoad]
public static class ValidationInputRecovery
{
    static ValidationInputRecovery()
    {
        EditorApplication.delayCall+=RecoverOrphans;
        EditorApplication.playModeStateChanged+=state=>
        {
            if(state==PlayModeStateChange.ExitingEditMode || state==PlayModeStateChange.EnteredEditMode)RecoverOrphans();
        };
        AssemblyReloadEvents.beforeAssemblyReload+=()=>Recover(true);
    }
    public static bool IsValidationDevice(InputDevice device)
    {
        return device.name=="Phase02Keyboard" || device.name=="Phase02Mouse"
            || device.name.StartsWith("Phase01Validation") || device.name.StartsWith("WelcomeValidation") || device.name.StartsWith("Room02Validation") || device.name.StartsWith("Room03Validation") || device.name.StartsWith("Room04Validation") || device.layout=="NeuroForgeAzertyTestKeyboard";
    }
    static void RecoverOrphans(){Recover(false);}
    static void Recover(bool reloading)
    {
        if(!reloading && Object.FindObjectsOfType<MonoBehaviour>().Any(m=>m.GetType().Name.EndsWith("PlayValidation")))return;
        var stale=InputSystem.devices.Where(IsValidationDevice).ToArray();
        if(stale.Length==0)return;
        foreach(var device in stale)InputSystem.RemoveDevice(device);
        foreach(var device in InputSystem.devices)
            if(device.native && (device is Keyboard || device is Mouse))
            {InputSystem.EnableDevice(device);device.MakeCurrent();}
        Debug.Log("NeuroForge: recovered interrupted validation input; real keyboard/mouse restored.");
    }
}
#endif
