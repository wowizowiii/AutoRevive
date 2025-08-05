using HarmonyLib;

namespace AetharNet.Mods.ZumbiBlocks2.AutoRevive.Patches;

[HarmonyPatch(typeof(PlayerMain))]
public static class PlayerMainPatch
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(PlayerMain.SetHealthState))]
    public static void ProcessRevive(PlayerMain __instance, PlayerMain.HealthState h)
    {
        if (!MultiplayerController.instance.IsOnlineServer()) return;
        
        if (h == PlayerMain.HealthState.Dying)
        {
            ReviveManager.StartRevive(__instance.lobbyPlayer.lobbyID);
        }
        else if (h == PlayerMain.HealthState.Dead)
        {
            ReviveManager.StopRevive(__instance.lobbyPlayer.lobbyID);
        }
    }
}
