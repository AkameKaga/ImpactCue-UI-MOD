using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Dizzlow.ImpactCue
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public sealed partial class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "com.dizzlow.impactcue";
        public const string PluginName = "ImpactCue-UI-MOD";
        public const string PluginVersion = "1.4.8";

        internal static ManualLogSource Log;
        internal static Plugin Instance;

        private Harmony _harmony;

        private void Awake()
        {
            Instance = this;
            Log = Logger;

            var configSnapshot = ReadConfigSnapshot();
            BindConfiguration();
            MigrateLegacyConfig(configSnapshot);

            CombatRuntime.Reset();
            _harmony = new Harmony(PluginGuid);
            CombatPatcher.Apply(_harmony);

            Logger.LogInfo("ImpactCue 1.4.8 loaded. Kill Feed layout uses anchors, safe areas, independent victim highlight styles, HUD editing, and smart floating-damage spread control.");
        }

        private void OnGUI()
        {
            if (Event.current == null)
                return;

            ImpactGui.Draw();
        }
    }
}
