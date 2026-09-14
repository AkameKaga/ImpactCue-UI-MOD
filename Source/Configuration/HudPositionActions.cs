using BepInEx.Configuration;
using UnityEngine;

namespace Dizzlow.ImpactCue
{
    public sealed partial class Plugin
    {
        private static void DrawHudPositionEditButton(ConfigEntryBase entry)
        {
            var enabled = entry.BoxedValue is bool value && value;
            var label = enabled ? "EXIT HUD POSITION EDIT MODE" : "ENTER HUD POSITION EDIT MODE";
            if (!GUILayout.Button(label, GUILayout.ExpandWidth(true)))
                return;

            entry.BoxedValue = !enabled;
            SaveConfig();
        }

        private static void DrawResetKillFeedPositionButton(ConfigEntryBase entry)
        {
            if (!GUILayout.Button("RESET KILL FEED POSITION", GUILayout.ExpandWidth(true)))
                return;

            ResetKillFeedPosition();
            entry.BoxedValue = false;
        }

        private static void DrawResetHitMarkerPositionButton(ConfigEntryBase entry)
        {
            if (!GUILayout.Button("RESET HIT MARKER POSITION", GUILayout.ExpandWidth(true)))
                return;

            ResetHitMarkerPosition();
            entry.BoxedValue = false;
        }

        private static void DrawResetDamagePositionButton(ConfigEntryBase entry)
        {
            if (!GUILayout.Button("RESET FLOATING DAMAGE POSITION", GUILayout.ExpandWidth(true)))
                return;

            ResetDamagePosition();
            entry.BoxedValue = false;
        }

        private static void DrawResetHudPositionsButton(ConfigEntryBase entry)
        {
            if (!GUILayout.Button("RESET ALL HUD POSITIONS", GUILayout.ExpandWidth(true)))
                return;

            ResetHudPositions();
            entry.BoxedValue = false;
        }

        internal static void ResetKillFeedPosition()
        {
            if (FeedAnchorPreset != null) FeedAnchorPreset.Value = KillFeedAnchorPreset.TopCenter;
            if (FeedOffsetX != null) FeedOffsetX.Value = 0f;
            if (FeedOffsetY != null) FeedOffsetY.Value = 32f;
            if (FeedAnchorX != null) FeedAnchorX.Value = 0.50f;
            if (FeedAnchorY != null) FeedAnchorY.Value = 0.075f;
            SaveConfig();
        }

        internal static void ResetHitMarkerPosition()
        {
            if (HitMarkerX != null) HitMarkerX.Value = 0.50f;
            if (HitMarkerY != null) HitMarkerY.Value = 0.50f;
            SaveConfig();
        }

        internal static void ResetDamagePosition()
        {
            if (DamageAnchorX != null) DamageAnchorX.Value = 0.50f;
            if (DamageAnchorY != null) DamageAnchorY.Value = 0.528f;
            SaveConfig();
        }

        internal static void ResetHudPositions()
        {
            ResetKillFeedPosition();
            ResetHitMarkerPosition();
            ResetDamagePosition();
            SaveConfig();
        }

        internal static void SaveConfig()
        {
            Instance?.Config.Save();
        }

        internal static void Debug(string message)
        {
            if (DebugLogging != null && DebugLogging.Value)
                Log?.LogInfo("[Debug] " + message);
        }

        internal static float HudTime
        {
            get
            {
                return UiAnimationFpsIndependent == null || UiAnimationFpsIndependent.Value
                    ? Time.unscaledTime
                    : Time.time;
            }
        }
    }
}
