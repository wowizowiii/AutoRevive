using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AetharNet.Mods.ZumbiBlocks2.AutoRevive;

public static class ReviveManager
{
    private static Explosion StunExplosion => ExplosionController.instance.predefExplosion[Explosion.ID.Stun - Explosion.ID.BossFlash];
    private static readonly Dictionary<int, Coroutine> Coroutines = new();

    public static void StartRevive(int lobbyID)
    {
        StopRevive(lobbyID);
        Coroutines.Add(lobbyID, ZBMain.instance.StartCoroutine(ReviveCoroutine(lobbyID)));
    }

    public static void StopRevive(int lobbyID)
    {
        if (!Coroutines.TryGetValue(lobbyID, out var coroutine)) return;
        
        ZBMain.instance.StopCoroutine(coroutine);
        Coroutines.Remove(lobbyID);
    }

    public static void ClearRevives()
    {
        foreach (var coroutine in Coroutines.Values)
        {
            ZBMain.instance.StopCoroutine(coroutine);
        }
        
        Coroutines.Clear();
    }

    private static IEnumerator ReviveCoroutine(int lobbyID)
    {
        yield return new WaitForSeconds(1.5f);

        var playerMain = PlayersController.instance.GetPlayer(lobbyID);
        
        FXPropsController.instance.SpawnProp(FXProp.ID.StunExplosion, playerMain.transform.position, Quaternion.identity, null, true);
        ExplosionController.instance.ProcessExplosionAgainstZombies(playerMain.transform.position, StunExplosion, lobbyID);
        
        yield return new WaitForSeconds(1.5f);
        
        ServerController.instance.speaker.SyncPlayerRevive(lobbyID);
        Coroutines.Remove(lobbyID);
    }
}
