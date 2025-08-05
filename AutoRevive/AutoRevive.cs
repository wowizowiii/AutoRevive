using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace AetharNet.Mods.ZumbiBlocks2.AutoRevive;

[BepInPlugin(PluginGUID, PluginName, PluginVersion)]
public class AutoRevive : BaseUnityPlugin
{
    public const string PluginGUID = "AetharNet.Mods.ZumbiBlocks2.AutoRevive";
    public const string PluginAuthor = "wowi";
    public const string PluginName = "AutoRevive";
    public const string PluginVersion = "0.2.0";

    internal new static ManualLogSource Logger;

    private void Awake()
    {
        Logger = base.Logger;
        Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), PluginGUID);
    }
}
