using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using SCPlus.plugin.func.lang;
using SCPlus.plugin.func.variable;
using SCPlus.plugin.patch;
using System;
using System.Linq;
namespace SCPlus.plugin;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
[BepInProcess("PlagueIncSC.exe")]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
    internal static readonly Harmony harmony = new(MyPluginInfo.PLUGIN_GUID);

    public static void LogDebug(object message)
    {
        Logger.LogDebug(message);
    }

    public static void LogInfo(object message)
    {
        Logger.LogInfo(message);
    }

    public static void LogError(object message)
    {
        Logger.LogError(message);
    }

    public static void LogWarning(object message)
    {
        Logger.LogWarning(message);
    }

    private void Awake()
    {
        Logger = base.Logger;

        bool x86Version = IntPtr.Size == 4;

#if (!USE_32_COMPAT)
        if (x86Version)
        {
            Logger.LogError($"Cannot start plugin - must use the 32-bit compatibility build on the win32beta branch!");
            return;
        }
#else
        if (!x86Version)
        {
            Logger.LogWarning($"Using the 32-bit compatibility build on the stable branch! Some features will be unavailable, use the 64-bit version of the mod to unlock them.");
        }
#endif

        // Plugin startup logic
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is starting loading...");
        general.Config.Awake();

        // Find patch handlers and apply the patches
        var baseType = typeof(BasePatchHandler);
        foreach (var type in baseType.Assembly.GetTypes().Where(type => type.IsSubclassOf(baseType) && !type.IsAbstract))
        {
            var property = AccessTools.PropertyGetter(type, "Instance");
            if (property != null)
            {
                (property.Invoke(null, []) as BasePatchHandler)?.Patch(harmony);
            }
        }

        VariableRegister.Awake();
        VariableUnrestrict.RemoveDiseaseTypes();
        VariableUnrestrict.WidenAccessibility();
        LanguageRegister.Awake();
        LanguageRegister.Init("English");

        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} has loaded.");
    }
}