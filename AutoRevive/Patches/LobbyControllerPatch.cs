using HarmonyLib;

namespace AetharNet.Mods.ZumbiBlocks2.AutoRevive.Patches;

[HarmonyPatch(typeof(LobbyController))]
public static class LobbyControllerPatch
{
    [HarmonyPrefix]
    [HarmonyPatch(nameof(LobbyController.RemovePlayer))]
    public static void CancelRevive(LobbyController __instance, int index)
    {
        if (MultiplayerController.instance.IsOnlineServer())
        {
            ReviveManager.StopRevive(__instance.players[index].lobbyID);
        }
    }
}
