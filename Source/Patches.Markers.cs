using HarmonyLib;
using UI;
using UnityEngine.ProBuilder.Shapes;

[HarmonyPatch(typeof(Inventory), "AddPoem")]
public static class Inventory_AddPoem
{
    [HarmonyPostfix]
    public static void Postfix(Inventory __instance, LocalizedPoem poem)
    {
        if (__instance != MainChar.Instance.Inventory)
            return;

        Manager.Instance.RemoveMarker<PoemMarkerData>(markerData => markerData.PoemId == poem.Id && markerData.PoemLevel == poem.Level);
    }
}

[HarmonyPatch(typeof(Lock), "Unlock")]
public static class Lock_Unlock
{
    [HarmonyPostfix]
    public static void Postfix(Lock __instance)
    {
        Manager.Instance.RemoveObjectMarker(__instance.gameObject);
    }
}


[HarmonyPatch(typeof(Actions.AltarBurialAction), "SuccessActivation")]
public static class AltarBurialAction_SuccessActivation
{
    [HarmonyPostfix]
    public static void Postfix(Actions.AltarBurialAction __instance)
    {
        Manager.Instance.RemoveObjectMarker(__instance.gameObject);
    }
}

[HarmonyPatch(typeof(Actions.AltarConsole), "SetArtifact")]
public static class AltarConsole_SetArtifact
{
    [HarmonyPostfix]
    public static void Postfix(Actions.AltarConsole __instance)
    {
        Manager.Instance.RemoveObjectMarker(__instance.gameObject);
    }
}

[HarmonyPatch(typeof(Actions.AltarWarriorAction), "SuccessActivation")]
public static class AltarWarriorAction_SuccessActivation
{
    [HarmonyPostfix]
    public static void Postfix(Actions.AltarWarriorAction __instance)
    {
        Manager.Instance.RemoveObjectMarker(__instance.gameObject);
    }
}

[HarmonyPatch(typeof(Actions.AvallorTombAction), "ActivateTomb")]
public static class AvallorTombAction_ActivateTomb
{
    [HarmonyPostfix]
    public static void Postfix(Actions.AvallorTombAction __instance)
    {
        Manager.Instance.RemoveObjectMarker(__instance.gameObject);
    }
}

[HarmonyPatch(typeof(Actions.CortStatueAction), "Activate")]
public static class CortStatueAction_Activate
{
    [HarmonyPostfix]
    public static void Postfix(Actions.CortStatueAction __instance)
    {
        ObjectInteraction objectInteraction = __instance.GetComponent<ObjectInteraction>();
        if (objectInteraction == null || objectInteraction.enabled)
            return;

        Manager.Instance.RemoveObjectMarker(__instance.gameObject);
    }
}


[HarmonyPatch(typeof(Actions.BatteryBoxAction), nameof(Actions.BatteryBoxAction.IsActivated), MethodType.Setter)]
public static class BatteryBoxAction_Activate
{
    [HarmonyPostfix]
    public static void Postfix(Actions.BatteryBoxAction __instance, ref bool value)
    {
        if (value)
        {
            Manager.Instance.RemoveObjectMarker(__instance.gameObject);
        }
    }
}

[HarmonyPatch(typeof(Actions.DistilleryMachineAction), "Activate")]
public static class DistilleryMachineAction_Activate
{
    [HarmonyPostfix]
    public static void Postfix(Actions.DistilleryMachineAction __instance)
    {
        ObjectInteraction objectInteraction = __instance.GetComponent<ObjectInteraction>();
        if (objectInteraction == null || objectInteraction.enabled)
            return;

        Manager.Instance.RemoveObjectMarker(__instance.gameObject);
    }
}

[HarmonyPatch(typeof(Actions.DoorAction), "UnlockDoor")]
public static class DoorAction_UnlockDoor
{
    [HarmonyPostfix]
    public static void Postfix(Actions.DoorAction __instance)
    {
        Manager.Instance.RemoveObjectMarker(__instance.gameObject);
    }
}

[HarmonyPatch(typeof(Actions.EnergyCoreSegmentAction), nameof(Actions.EnergyCoreSegmentAction.IsActivated), MethodType.Setter)]
public static class EnergyCoreSegmentAction_CompleteActivation
{
    [HarmonyPostfix]
    public static void Postfix(Actions.EnergyCoreSegmentAction __instance, ref bool value)
    {
        if (value)
        {
            Manager.Instance.RemoveObjectMarker(__instance.gameObject);
        }
    }
}

[HarmonyPatch(typeof(Actions.HeroPedestalAction), nameof(Actions.HeroPedestalAction.IsActivated), MethodType.Setter)]
public static class HeroPedestalAction_CompleteActivation
{
    [HarmonyPostfix]
    public static void Postfix(Actions.HeroPedestalAction __instance, ref bool value)
    {
        if (value)
        {
            Manager.Instance.RemoveObjectMarker(__instance.gameObject);
        }
    }
}

[HarmonyPatch(typeof(Actions.PedestalAction), "ActivatePedestal")]
public static class PedestalAction_ActivatePedestal
{
    [HarmonyPostfix]
    public static void Postfix(Actions.PedestalAction __instance)
    {
        Manager.Instance.RemoveObjectMarker(__instance.gameObject);
    }
}

[HarmonyPatch(typeof(Actions.SithClockAction), "LaunchingMechanism")]
public static class SithClockAction_LaunchingMechanism
{
    [HarmonyPostfix]
    public static void Postfix(Actions.SithClockAction __instance)
    {
        Manager.Instance.RemoveObjectMarker(__instance.gameObject);
    }
}

[HarmonyPatch(typeof(Actions.SoolObeliskAction), "SuccessActivation")]
public static class SoolObeliskAction_SuccessActivation
{
    [HarmonyPostfix]
    public static void Postfix(Actions.SoolObeliskAction __instance)
    {
        Manager.Instance.RemoveObjectMarker(__instance.gameObject);
    }
}

[HarmonyPatch(typeof(Actions.StaticLampAction), "DestroyLamp")]
public static class StaticLampAction_DestroyLamp
{
    [HarmonyPostfix]
    public static void Postfix(Actions.StaticLampAction __instance)
    {
        Manager.Instance.RemoveObjectMarker(__instance.gameObject);
    }
}

[HarmonyPatch(typeof(Actions.StellarAnvilAction), "ActivateAnvil")]
public static class StellarAnvilAction_SuccessActivation
{
    [HarmonyPostfix]
    public static void Postfix(Actions.StellarAnvilAction __instance)
    {
        Manager.Instance.RemoveObjectMarker(__instance.gameObject);
    }
}

[HarmonyPatch(typeof(Actions.StoneCoffinAction), "InstallSkull")]
public static class StoneCoffinAction_InstallSkull
{
    [HarmonyPostfix]
    public static void Postfix(Actions.StoneCoffinAction __instance)
    {
        Manager.Instance.RemoveObjectMarker(__instance.gameObject);
    }
}

[HarmonyPatch(typeof(Actions.SwitchAction), "DisableSwitch")]
public static class SwitchAction_DisableSwitch
{
    [HarmonyPostfix]
    public static void Postfix(Actions.SwitchAction __instance)
    {
        Manager.Instance.RemoveObjectMarker(__instance.gameObject);
    }
}

[HarmonyPatch(typeof(Inventory), "AddItem")]
public static class Inventory_AddItem
{
    [HarmonyPostfix]
    public static void Postfix(Inventory __instance, HandItems.HandItem item, bool isSilent, bool autoEquip, bool loadedFromSave)
    {
        if (__instance != MainChar.Instance.Inventory)
            return;

        Manager.Instance.RemoveObjectMarker(item.gameObject);
    }
}

[HarmonyPatch(typeof(Inventory), "AddNote")]
public static class Inventory_AddNote
{
    [HarmonyPostfix]
    public static void Postfix(Inventory __instance, HandItems.Note note, bool showHint)
    {
        if (__instance != MainChar.Instance.Inventory)
            return;

        Manager.Instance.RemoveObjectMarker(note.gameObject);
    }
}