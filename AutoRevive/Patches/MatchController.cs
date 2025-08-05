using HarmonyLib;

namespace AetharNet.Mods.ZumbiBlocks2.AutoRevive.Patches;

[HarmonyPatch(typeof(MatchController))]
public static class MatchControllerPatch
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(MatchController.EnterGameOver))]
    public static void ClearAllRevives()
    {
        ReviveManager.ClearRevives();
    }
}
