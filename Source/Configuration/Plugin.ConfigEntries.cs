using System;
using BepInEx.Configuration;
using UnityEngine;

namespace Dizzlow.ImpactCue
{
    public sealed partial class Plugin
    {
        // 01. General
        internal static ConfigEntry<bool> ImpactCueEnabled;
        internal static ConfigEntry<bool> HudPositionEditMode;
        internal static ConfigEntry<float> GlobalHudScale;
        internal static ConfigEntry<float> GlobalHudOpacity;

        // 02. Hit Marker
        internal static ConfigEntry<bool> EnableHitMarker;
        internal static ConfigEntry<bool> ShowHitMarkerWhileAiming;
        internal static ConfigEntry<Color> HitMarkerColor;
        internal static ConfigEntry<MarkerStyleMode> HitMarkerStyle;
        internal static ConfigEntry<float> HitDuration;
        internal static ConfigEntry<float> MarkerScale;
        internal static ConfigEntry<float> MarkerThickness;
        internal static ConfigEntry<float> MarkerGap;
        internal static ConfigEntry<bool> UseKillMarkerColor;
        internal static ConfigEntry<Color> KillMarkerColor;
        internal static ConfigEntry<bool> UseHeadshotMarkerColor;
        internal static ConfigEntry<Color> HeadshotHitMarkerColor;

        // 03. Floating Damage
        internal static ConfigEntry<bool> ShowDamageNumber;
        internal static ConfigEntry<Color> DamageColor;
        internal static ConfigEntry<Color> HeadshotDamageColor;
        internal static ConfigEntry<float> DamageFloatDuration;
        internal static ConfigEntry<float> DamageFloatRise;
        internal static ConfigEntry<float> DamageScale;
        internal static ConfigEntry<bool> DamageFadeOut;
        internal static ConfigEntry<bool> DamageShowDecimal;
        internal static ConfigEntry<bool> CombineRapidHits;
        internal static ConfigEntry<float> DamageMergeWindow;
        internal static ConfigEntry<bool> PreventDamageOverlap;
        internal static ConfigEntry<DamageSpreadPattern> DamageSpreadMode;
        internal static ConfigEntry<float> DamageMinimumSeparation;
        internal static ConfigEntry<float> DamageMaximumOffset;

        // 04. Kill Feed
        internal static ConfigEntry<bool> EnableKillFeed;
        internal static ConfigEntry<bool> OwnKillsOnly;
        internal static ConfigEntry<float> FeedDuration;
        internal static ConfigEntry<int> MaxFeedEntries;
        internal static ConfigEntry<float> FeedScale;
        internal static ConfigEntry<float> FeedFadeDuration;
        internal static ConfigEntry<Color> KillerNameColor;
        internal static ConfigEntry<Color> VictimNameColor;
        internal static ConfigEntry<Color> DistanceColor;
        internal static ConfigEntry<Color> WeaponNameColor;
        internal static ConfigEntry<Color> HeadshotColor;

        // 05. Kill Feed Layout
        internal static ConfigEntry<KillFeedAnchorPreset> FeedAnchorPreset;
        internal static ConfigEntry<float> FeedOffsetX;
        internal static ConfigEntry<float> FeedOffsetY;
        internal static ConfigEntry<KillFeedHeaderMode> FeedHeaderMode;
        internal static ConfigEntry<float> FeedHeaderSpacing;
        internal static ConfigEntry<float> FeedEntrySpacing;
        internal static ConfigEntry<float> FeedElementSpacing;

        // 06. Kill Feed Safe Area
        internal static ConfigEntry<bool> UseKillFeedSafeArea;
        internal static ConfigEntry<float> SafeMarginTop;
        internal static ConfigEntry<float> SafeMarginBottom;
        internal static ConfigEntry<float> SafeMarginLeft;
        internal static ConfigEntry<float> SafeMarginRight;

        // 07. Kill Feed Animation
        internal static ConfigEntry<KillFeedAnimationPreset> FeedAnimationPreset;
        internal static ConfigEntry<float> FeedAnimationSpeed;
        internal static ConfigEntry<VictimHighlightStyle> VictimHighlight;
        internal static ConfigEntry<float> VictimPulseStrength;
        internal static ConfigEntry<int> VictimPulseCount;
        internal static ConfigEntry<float> VictimHighlightDuration;
        internal static ConfigEntry<float> VictimFlickerSpeed;

        // 08. Kill Feed Elements
        internal static ConfigEntry<bool> ShowKillerName;
        internal static ConfigEntry<bool> ShowVictimName;
        internal static ConfigEntry<bool> ShowWeaponName;
        internal static ConfigEntry<bool> ShowDistance;
        internal static ConfigEntry<bool> ShowFeedHeadshotMarker;

        // 09. HUD Position
        internal static ConfigEntry<float> FeedAnchorX;
        internal static ConfigEntry<float> FeedAnchorY;
        internal static ConfigEntry<float> HitMarkerX;
        internal static ConfigEntry<float> HitMarkerY;
        internal static ConfigEntry<float> DamageAnchorX;
        internal static ConfigEntry<float> DamageAnchorY;
        internal static ConfigEntry<bool> HudCenterSnap;
        internal static ConfigEntry<float> HudSnapDistance;
        internal static ConfigEntry<bool> HudSafeAreaSnap;
        internal static ConfigEntry<bool> ResetKillFeedPositionAction;
        internal static ConfigEntry<bool> ResetHitMarkerPositionAction;
        internal static ConfigEntry<bool> ResetDamagePositionAction;
        internal static ConfigEntry<bool> ResetHudPositionsAction;

        // 10. Advanced
        internal static ConfigEntry<int> MaxActiveDamageNumbers;
        internal static ConfigEntry<bool> UiAnimationFpsIndependent;
        internal static ConfigEntry<bool> DebugLogging;

        // BepInEx.ConfigurationManager reads this optional tag by reflection.
        // ImpactCue still works without ConfigurationManager installed.
        private sealed class ConfigurationManagerAttributes
        {
            public Action<ConfigEntryBase> CustomDrawer;
            public int? Order;
            public bool? IsAdvanced;
            public bool? Browsable;
        }

        private static ConfigurationManagerAttributes Ui(int order, bool advanced = false)
        {
            return new ConfigurationManagerAttributes { Order = order, IsAdvanced = advanced };
        }
    }
}
