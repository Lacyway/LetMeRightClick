using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using LetMeRightClick.Patches;
using SPTushonka.Reflection.Patching;

namespace LetMeRightClick;

[BepInPlugin("com.lacyway.lmrc", "LetMeRightClick", PluginVersion)]
[BepInDependency("com.sptushonka.core")]
internal class LMRC_Plugin : BasePlugin
{
    public const string PluginVersion = "1.1.1";

    internal static ManualLogSource LMRC_Logger;

    public override void Load()
    {
        LMRC_Logger = Log;
        LMRC_Logger.LogInfo($"{nameof(LMRC_Plugin)} has been loaded.");

        new ItemUiContext_GetItemContextInteractions_Patch().Enable();
        ModulePatch.Summarise(nameof(LetMeRightClick));
    }
}
