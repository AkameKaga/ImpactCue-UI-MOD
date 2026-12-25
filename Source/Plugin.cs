using System;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;

namespace Dizzlow.ImpactCue
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public sealed partial class Plugin : BasePlugin
    {
        public const string PluginGuid = "com.dizzlow.impactcue";
        public const string PluginName = "ImpactCue-UI-MOD";
        public const string PluginVersion = "2.0.3";

        internal static new ManualLogSource Log { get; private set; }
        internal static Plugin Instance { get; private set; }
        internal static GameObject HostGameObject { get; private set; }

        internal GameObject gameObject => HostGameObject;

        internal Coroutine StartCoroutine(System.Collections.IEnumerator routine)
        {
            if (_behaviour == null || routine == null)
                return null;

            return BepInEx.Unity.IL2CPP.Utils.MonoBehaviourExtensions.StartCoroutine(_behaviour, routine);
        }

        private Harmony _harmony;
        private ImpactCueBehaviour _behaviour;

        public override void Load()
        {
            Instance = this;
            Log = base.Log;

            _behaviour = AddComponent<ImpactCueBehaviour>();
            HostGameObject = _behaviour != null ? _behaviour.gameObject : null;

            FactionIconResolver.Initialize();
            BossIconResolver.Initialize();
            OwnKillLogoManager.Initialize();
            CustomFactionIconManager.Initialize();
            ImpactGui.PreloadTacticalIcons();
            Log.LogInfo("Faction icon validation active: strict USEC/BEAR/SCAV matching with bounded per-raid discovery.");

            KillSoundManager.EnsureCustomSoundDirectory();
            var configSnapshot = NormalizeLegacyPresetNamesAndReadConfigSnapshot();
            BindConfiguration();
            HudPerformanceDiagnostics.Reset();
            BindArmorZoneHud();
            ArmorZoneHud.LoadTextures();
            WeaponIconRegistry.Initialize();
            InitializeLocalization();
            MigrateLegacyConfig(configSnapshot);
            InitializeExternalConfigSync();
            ImpactGui.PreloadCrosshairResources();
            ExternalCrosshairManager.Initialize();
            OwnKillLogoManager.PreloadConfiguredTexture();
            CustomFactionIconManager.PreloadConfiguredTextures();
            ExternalCrosshairManager.PreloadConfiguredTexture();

            KillSoundManager.Initialize(HostGameObject);
            HitSoundManager.Initialize(HostGameObject);
            LowAmmoWarningManager.Initialize(HostGameObject);
            KillSoundManager.PreloadConfiguredPresets();
            HitSoundManager.PreloadConfiguredPresets();
            CombatRuntime.Reset();
            HudTelemetryRuntime.Reset();
            RaidRuntimeData.Reset();
            _harmony = new Harmony(PluginGuid);
            CombatPatcher.Apply(_harmony);
            RaidRuntimePatcher.Apply(_harmony);
            HudEditInputBlocker.Apply(_harmony);
            FikaCompatibility.Initialize(_harmony);

            Log.LogInfo("ImpactCue 2.0.3 (SPT 5.0 IL2CPP) loaded. Armor/flesh hit audio, combat feedback, tactical HUD, and raid compass are active.");
        }

        public override bool Unload()
        {
            ShutdownRuntime();
            if (_behaviour != null)
            {
                UnityEngine.Object.Destroy(_behaviour);
                _behaviour = null;
            }
            HostGameObject = null;
            return base.Unload();
        }

        internal void OnRuntimeUpdate()
        {
            UpdateExternalConfigSync();
            StandaloneSettingsWindow.PollHotkey();
            HudEditInputBlocker.Update();
            ProcessPendingHudSettingsNavigation();
            UpdateRaidCompassKeyReveal();
            KillSoundManager.Update();
            HitSoundManager.Update();
            using (HudPerformanceDiagnostics.MeasureUpdate(HudPerformanceDiagnostics.Metric.FikaUpdate))
                FikaCompatibility.Update();
            using (HudPerformanceDiagnostics.MeasureUpdate(HudPerformanceDiagnostics.Metric.TelemetryUpdate))
                HudTelemetryRuntime.Update();
            using (HudPerformanceDiagnostics.MeasureUpdate(HudPerformanceDiagnostics.Metric.LowAmmoWarningUpdate))
                LowAmmoWarningManager.Update();
            using (HudPerformanceDiagnostics.MeasureUpdate(HudPerformanceDiagnostics.Metric.ArmorZoneUpdate))
                ArmorZoneHud.Update();
            using (HudPerformanceDiagnostics.MeasureUpdate(HudPerformanceDiagnostics.Metric.FactionDiscoveryUpdate))
                FactionIconResolver.UpdateDiscovery();
        }

        internal void OnRuntimeLateUpdate()
        {
            HudEditInputBlocker.LateUpdate();
        }

        internal void OnRuntimeGui()
        {
            StandaloneSettingsWindow.HandleHotkeyEvent();
            StandaloneSettingsWindow.HandleNumericInputEvent();
            using (HudPerformanceDiagnostics.MeasureDraw(HudPerformanceDiagnostics.Metric.HudDrawTotal))
                ImpactGui.Draw();
            StandaloneSettingsWindow.Draw();
        }

        internal void ShutdownRuntime()
        {
            HudPerformanceDiagnostics.Reset();
            CombatRuntime.Reset();
            ArmorHitIconRenderer.Shutdown();
            ArmorZoneHud.Shutdown();
            ImpactGui.ReleaseCrosshairResources();
            ImpactGui.ReleaseTacticalIconResources();
            ImpactGui.ReleaseRaidCompassResources();
            ImpactGui.ReleaseBtrPassengerHudResources();
            ImpactGui.ReleaseRaidLocationBannerResources();
            TargetIdentityIcons.Shutdown();
            WeaponIconRegistry.Shutdown();
            OwnKillLogoManager.Shutdown();
            CustomFactionIconManager.Shutdown();
            ImpactGui.ReleaseKillFeedFontResources();
            ImpactGui.ReleaseStripTextures();
            BossIconResolver.Shutdown();
            FactionIconResolver.Shutdown();
            ExternalCrosshairManager.Release();
            StandaloneSettingsWindow.Shutdown();
            HudEditInputBlocker.Shutdown();
            UnbindConfigurationEvents();
            HudTelemetryRuntime.Reset();
            RaidRuntimeData.Reset();
            LowAmmoWarningManager.Shutdown();
            HitSoundManager.Shutdown();
            KillSoundManager.Shutdown();
            FikaCompatibility.Shutdown();
            LocalizationManager.Shutdown();
            try { _harmony?.UnpatchSelf(); } catch { }
            _harmony = null;
            Instance = null;
            Log = null;
        }
    }

    public sealed class ImpactCueBehaviour : MonoBehaviour
    {
        public ImpactCueBehaviour(IntPtr ptr) : base(ptr)
        {
        }

        private void Update()
        {
            Plugin.Instance?.OnRuntimeUpdate();
        }

        private void LateUpdate()
        {
            Plugin.Instance?.OnRuntimeLateUpdate();
        }

        private void OnGUI()
        {
            if (Event.current == null)
                return;

            Plugin.Instance?.OnRuntimeGui();
        }

        private void OnDestroy()
        {
            Plugin.Instance?.ShutdownRuntime();
        }
    }
}
