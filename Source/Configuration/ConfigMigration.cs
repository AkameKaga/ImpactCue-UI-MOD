using System;
using System.IO;
using BepInEx.Configuration;
using UnityEngine;

namespace Dizzlow.ImpactCue
{
    public sealed partial class Plugin
    {
        private string ReadConfigSnapshot()
        {
            try
            {
                return File.Exists(Config.ConfigFilePath) ? File.ReadAllText(Config.ConfigFilePath) : string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        private static bool ContainsSetting(string raw, string section, string key)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return false;

            var currentSection = string.Empty;
            var lines = raw.Replace("\r", string.Empty).Split('\n');
            foreach (var rawLine in lines)
            {
                var line = rawLine.Trim();
                if (line.Length == 0 || line.StartsWith("#"))
                    continue;

                if (line.StartsWith("[") && line.EndsWith("]"))
                {
                    currentSection = line.Substring(1, line.Length - 2).Trim();
                    continue;
                }

                if (!string.Equals(currentSection, section, StringComparison.Ordinal))
                    continue;

                var equals = line.IndexOf('=');
                if (equals <= 0)
                    continue;

                var foundKey = line.Substring(0, equals).Trim();
                if (string.Equals(foundKey, key, StringComparison.Ordinal))
                    return true;
            }

            return false;
        }

        private void MigrateLegacy<T>(string raw, string oldSection, string oldKey, string newSection, string newKey, ConfigEntry<T> target)
        {
            if (ContainsSetting(raw, newSection, newKey) || !ContainsSetting(raw, oldSection, oldKey))
                return;

            var legacy = Config.Bind(oldSection, oldKey, target.Value,
                new ConfigDescription("Legacy ImpactCue setting retained only for automatic migration.", null,
                    new ConfigurationManagerAttributes { Browsable = false }));
            target.Value = legacy.Value;
        }

        private void MigrateLegacyConfig(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return;

            MigrateLegacy(raw, "Hit Marker", "Enabled", "02. Hit Marker", "Hit Marker Enabled", EnableHitMarker);
            MigrateLegacy(raw, "Hit Marker", "Show While Aiming / Scoped", "02. Hit Marker", "Show Hit Marker While Scoped", ShowHitMarkerWhileAiming);
            MigrateLegacy(raw, "Hit Marker", "Show Floating Damage", "03. Floating Damage", "Floating Damage Enabled", ShowDamageNumber);
            MigrateLegacy(raw, "Hit Marker", "Marker Duration", "02. Hit Marker", "Duration", HitDuration);
            MigrateLegacy(raw, "Hit Marker", "Marker Scale", "02. Hit Marker", "Size", MarkerScale);
            MigrateLegacy(raw, "Hit Marker Position", "Position X", "09. HUD Position", "Hit Marker X", HitMarkerX);
            MigrateLegacy(raw, "Hit Marker Position", "Position Y", "09. HUD Position", "Hit Marker Y", HitMarkerY);
            MigrateLegacy(raw, "06. HUD Position", "Hit Marker X", "09. HUD Position", "Hit Marker X", HitMarkerX);
            MigrateLegacy(raw, "06. HUD Position", "Hit Marker Y", "09. HUD Position", "Hit Marker Y", HitMarkerY);

            MigrateLegacy(raw, "Floating Damage", "Duration", "03. Floating Damage", "Duration", DamageFloatDuration);
            MigrateLegacy(raw, "Floating Damage", "Rise", "03. Floating Damage", "Float Distance", DamageFloatRise);
            MigrateLegacy(raw, "Floating Damage", "Scale", "03. Floating Damage", "Font Size", DamageScale);
            MigrateLegacy(raw, "03. Floating Damage", "Minimum Separation", "03. Floating Damage", "Minimum Damage Separation", DamageMinimumSeparation);
            MigrateLegacy(raw, "Floating Damage Position", "Position X", "09. HUD Position", "Floating Damage X", DamageAnchorX);
            MigrateLegacy(raw, "Floating Damage Position", "Position Y", "09. HUD Position", "Floating Damage Y", DamageAnchorY);
            MigrateLegacy(raw, "06. HUD Position", "Floating Damage X", "09. HUD Position", "Floating Damage X", DamageAnchorX);
            MigrateLegacy(raw, "06. HUD Position", "Floating Damage Y", "09. HUD Position", "Floating Damage Y", DamageAnchorY);

            MigrateLegacy(raw, "Kill Feed", "Enabled", "04. Kill Feed", "Kill Feed Enabled", EnableKillFeed);
            MigrateLegacy(raw, "Kill Feed", "Own Kills Only", "04. Kill Feed", "Own Kills Only", OwnKillsOnly);
            MigrateLegacy(raw, "Kill Feed", "Duration", "04. Kill Feed", "Display Duration", FeedDuration);
            MigrateLegacy(raw, "Kill Feed", "Max Entries", "04. Kill Feed", "Max Entries", MaxFeedEntries);
            MigrateLegacy(raw, "Kill Feed", "Scale", "04. Kill Feed", "Font / UI Size", FeedScale);
            MigrateLegacy(raw, "04. Kill Feed", "Entry Spacing", "05. Kill Feed Layout", "Kill Feed Entry Spacing", FeedEntrySpacing);
            MigrateLegacy(raw, "04. Kill Feed", "Animation Preset", "07. Kill Feed Animation", "Animation Preset", FeedAnimationPreset);
            MigrateLegacy(raw, "04. Kill Feed", "Animation Speed", "07. Kill Feed Animation", "Animation Speed", FeedAnimationSpeed);
            MigrateLegacy(raw, "04. Kill Feed", "Victim Pulse Strength", "07. Kill Feed Animation", "Victim Pulse Strength", VictimPulseStrength);
            MigrateLegacy(raw, "04. Kill Feed", "Victim Pulse Count", "07. Kill Feed Animation", "Victim Pulse Count", VictimPulseCount);

            // Upgrade old untouched defaults to the stronger 1.4.8 defaults while preserving
            // values that the user actually customized.
            if (!ContainsSetting(raw, "07. Kill Feed Animation", "Victim Pulse Strength")
                && ContainsSetting(raw, "04. Kill Feed", "Victim Pulse Strength")
                && Math.Abs(VictimPulseStrength.Value - 0.55f) < 0.001f)
                VictimPulseStrength.Value = 0.75f;

            if (!ContainsSetting(raw, "03. Floating Damage", "Minimum Damage Separation")
                && ContainsSetting(raw, "03. Floating Damage", "Minimum Separation")
                && Math.Abs(DamageMinimumSeparation.Value - 6f) < 0.001f)
                DamageMinimumSeparation.Value = 18f;

            MigrateLegacy(raw, "Kill Feed", "Show Weapon Category Icon", "08. Kill Feed Elements", "Show Weapon Name", ShowWeaponName);
            MigrateLegacy(raw, "05. Kill Feed Elements", "Show Weapon Icon", "08. Kill Feed Elements", "Show Weapon Name", ShowWeaponName);
            MigrateLegacy(raw, "05. Kill Feed Elements", "Show Weapon Name", "08. Kill Feed Elements", "Show Weapon Name", ShowWeaponName);
            MigrateLegacy(raw, "05. Kill Feed Elements", "Show Killer Name", "08. Kill Feed Elements", "Show Killer Name", ShowKillerName);
            MigrateLegacy(raw, "05. Kill Feed Elements", "Show Victim Name", "08. Kill Feed Elements", "Show Victim Name", ShowVictimName);
            MigrateLegacy(raw, "Kill Feed", "Show Distance", "08. Kill Feed Elements", "Show Distance", ShowDistance);
            MigrateLegacy(raw, "05. Kill Feed Elements", "Show Distance", "08. Kill Feed Elements", "Show Distance", ShowDistance);
            MigrateLegacy(raw, "05. Kill Feed Elements", "Show Headshot Marker", "08. Kill Feed Elements", "Show Headshot Marker", ShowFeedHeadshotMarker);

            MigrateLegacy(raw, "Kill Feed Position", "Position X", "09. HUD Position", "Custom Kill Feed X", FeedAnchorX);
            MigrateLegacy(raw, "Kill Feed Position", "Position Y", "09. HUD Position", "Custom Kill Feed Y", FeedAnchorY);
            MigrateLegacy(raw, "06. HUD Position", "Kill Feed X", "09. HUD Position", "Custom Kill Feed X", FeedAnchorX);
            MigrateLegacy(raw, "06. HUD Position", "Kill Feed Y", "09. HUD Position", "Custom Kill Feed Y", FeedAnchorY);
            MigrateLegacy(raw, "06. HUD Position", "Center Snap", "09. HUD Position", "Center Snap", HudCenterSnap);
            MigrateLegacy(raw, "06. HUD Position", "Center Snap Distance", "09. HUD Position", "Center Snap Distance", HudSnapDistance);

            MigrateLegacy(raw, "Colors", "Hit Marker", "02. Hit Marker", "Color", HitMarkerColor);
            MigrateLegacy(raw, "Colors", "Floating Damage", "03. Floating Damage", "Color", DamageColor);
            MigrateLegacy(raw, "Colors", "Killer Name", "04. Kill Feed", "Killer Name Color", KillerNameColor);
            MigrateLegacy(raw, "Colors", "Victim Name", "04. Kill Feed", "Victim Name Color", VictimNameColor);
            MigrateLegacy(raw, "Colors", "Distance", "04. Kill Feed", "Distance Color", DistanceColor);
            MigrateLegacy(raw, "Colors", "Weapon Icon", "04. Kill Feed", "Weapon Name Color", WeaponNameColor);
            MigrateLegacy(raw, "04. Kill Feed", "Weapon Icon Color", "04. Kill Feed", "Weapon Name Color", WeaponNameColor);
            MigrateLegacy(raw, "Colors", "Headshot Marker", "04. Kill Feed", "Headshot Marker Color", HeadshotColor);
            MigrateLegacy(raw, "HUD Position Editor", "HUD Position Edit Mode", "01. General", "HUD Position Edit Mode", HudPositionEditMode);
            MigrateLegacy(raw, "08. Advanced", "Maximum Damage Numbers", "10. Advanced", "Maximum Damage Numbers", MaxActiveDamageNumbers);
            MigrateLegacy(raw, "08. Advanced", "Debug Logging", "10. Advanced", "Debug Logging", DebugLogging);

            // 1.4.7 stored Kill Feed as a normalized right-edge/top coordinate. Preserve custom
            // user positions, but untouched 1.4.7 defaults move to the new TopCenter anchor.
            var hadOldFeedX = ContainsSetting(raw, "06. HUD Position", "Kill Feed X") || ContainsSetting(raw, "Kill Feed Position", "Position X");
            var hadOldFeedY = ContainsSetting(raw, "06. HUD Position", "Kill Feed Y") || ContainsSetting(raw, "Kill Feed Position", "Position Y");
            if ((hadOldFeedX || hadOldFeedY) && !ContainsSetting(raw, "05. Kill Feed Layout", "Kill Feed Anchor"))
            {
                var oldLooksDefault = Math.Abs(FeedAnchorX.Value - 0.985f) < 0.002f && Math.Abs(FeedAnchorY.Value - 0.045f) < 0.002f;
                if (oldLooksDefault)
                {
                    FeedAnchorPreset.Value = KillFeedAnchorPreset.TopCenter;
                    FeedOffsetX.Value = 0f;
                    FeedOffsetY.Value = 32f;
                }
                else
                {
                    FeedAnchorPreset.Value = KillFeedAnchorPreset.Custom;
                    FeedAnchorY.Value = Mathf.Clamp01(FeedAnchorY.Value + 32f / 1080f);
                }
            }

            Config.Save();
        }
    }
}
