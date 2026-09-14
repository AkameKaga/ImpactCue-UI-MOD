using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dizzlow.ImpactCue
{
    internal static partial class ImpactGui
    {
        private enum DragTarget
        {
            None,
            KillFeed,
            HitMarker,
            FloatingDamage
        }

        private struct VictimHighlightState
        {
            public float AlphaMultiplier;
            public float FlashAmount;
            public float BracketAlpha;
        }

        private static GUIStyle _damageStyle;
        private static GUIStyle _feedNameStyle;
        private static GUIStyle _feedDistanceStyle;
        private static GUIStyle _editorHintStyle;

        private static DragTarget _dragTarget;
        private static Vector2 _dragLastMouse;

        internal static void Draw()
        {
            EnsureStyles();
            GUI.depth = -1000;

            var editing = Plugin.HudPositionEditMode.Value;
            if (!Plugin.ImpactCueEnabled.Value && !editing)
            {
                _dragTarget = DragTarget.None;
                return;
            }

            if (Plugin.EnableHitMarker.Value || editing)
                DrawHitMarker(editing);

            if (Plugin.ShowDamageNumber.Value || editing)
                DrawFloatingDamage(editing);

            if (Plugin.EnableKillFeed.Value || editing)
                DrawKillFeed(editing);

            if (editing)
                DrawEditorHint();
            else
                _dragTarget = DragTarget.None;
        }

        private static void EnsureStyles()
        {
            if (_damageStyle != null)
                return;

            _damageStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                clipping = TextClipping.Overflow
            };

            _feedNameStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleLeft,
                fontStyle = FontStyle.Bold,
                clipping = TextClipping.Clip
            };

            _feedDistanceStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleRight,
                fontStyle = FontStyle.Bold,
                clipping = TextClipping.Clip
            };

            _editorHintStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                clipping = TextClipping.Overflow
            };
        }

    }
}
