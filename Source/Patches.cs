using HarmonyLib;

[HarmonyPatch(typeof(UI.UserInterface), "Awake")]
public static class UserInterface_Awake
{
    public static void Prefix()
    {
        if (Manager.Instance != null)
            return;

        Manager.Create("Map.Manager");
    }
}

[HarmonyPatch(typeof(UI.UserInterface), "ShowMenu")]
public static class UserInterface_ShowMenu
{
    public static void Prefix()
    {
        Manager.Instance.SetState(State.Menu);
    }
}

[HarmonyPatch(typeof(UI.UserInterface), "ResumeGame")]
public static class UserInterface_ResumeGame
{
    public static void Prefix()
    {
        Manager.Instance.SetState(State.Game);
    }
}

[HarmonyPatch(typeof(UI.Dialogs.HubDialog), "ShowHero")]
public static class HubDialog_ShowHero
{
    public static void Prefix()
    {
        Manager.Instance.SetState(State.Menu);
    }
}

[HarmonyPatch(typeof(UI.Dialogs.HubDialog), "ShowInventory")]
public static class HubDialog_ShowInventory
{
    public static void Prefix()
    {
        Manager.Instance.SetState(State.Menu);
    }
}

[HarmonyPatch(typeof(UI.Dialogs.HubDialog), "ShowJournal")]
public static class HubDialog_ShowJournal
{
    public static void Prefix()
    {
        Manager.Instance.SetState(State.Menu);
    }
}

[HarmonyPatch(typeof(UI.Dialogs.HubDialog), "HideDialog")]
public static class HubDialog_HideDialog
{
    public static void Prefix()
    {
        Manager.Instance.SetState(State.Game);
    }
}

[HarmonyPatch(typeof(UI.Dialogs.ContainerDialog), "ShowDialog")]
public static class ContainerDialog_ShowDialog
{
    public static void Prefix()
    {
        Manager.Instance.SetState(State.Menu);
    }
}

[HarmonyPatch(typeof(UI.Dialogs.ContainerDialog), "HideDialog")]
public static class ContainerDialog_HideDialog
{
    public static void Prefix()
    {
        Manager.Instance.SetState(State.Game);
    }
}