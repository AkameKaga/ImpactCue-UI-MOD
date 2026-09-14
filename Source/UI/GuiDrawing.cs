using System;
using UnityEngine;

namespace Dizzlow.ImpactCue
{
    internal static partial class ImpactGui
    {
        private static Color WithAlpha(Color color, float alpha)
        {
            var opacity = Plugin.GlobalHudOpacity != null ? Mathf.Clamp01(Plugin.GlobalHudOpacity.Value) : 1f;
            return new Color(color.r, color.g, color.b, color.a * alpha * opacity);
        }

        private static void DrawHeadshotMarker(Vector2 center, float size, Color color)
        {
            var thin = Math.Max(1f, size * 0.23f);
            DrawSolid(new Rect(center.x - thin * 0.5f, center.y - thin * 0.5f, thin, thin), color);
            DrawSolid(new Rect(center.x - thin * 0.5f, center.y - size, thin, size * 0.52f), color);
            DrawSolid(new Rect(center.x - thin * 0.5f, center.y + size * 0.48f, thin, size * 0.52f), color);
            DrawSolid(new Rect(center.x - size, center.y - thin * 0.5f, size * 0.52f, thin), color);
            DrawSolid(new Rect(center.x + size * 0.48f, center.y - thin * 0.5f, size * 0.52f, thin), color);
        }

        private static void DrawLabelWithShadow(Rect rect, string text, GUIStyle style, Color color, float alpha, float shadowOffset)
        {
            var opacity = Plugin.GlobalHudOpacity != null ? Mathf.Clamp01(Plugin.GlobalHudOpacity.Value) : 1f;
            style.normal.textColor = new Color(0f, 0f, 0f, 0.72f * alpha * opacity);
            GUI.Label(new Rect(rect.x + shadowOffset, rect.y + shadowOffset, rect.width, rect.height), text, style);
            style.normal.textColor = color;
            GUI.Label(rect, text, style);
        }

        private static void DrawRotatedBar(Vector2 center, float length, float thickness, float angle, Color color)
        {
            var oldMatrix = GUI.matrix;
            GUIUtility.RotateAroundPivot(angle, center);
            DrawSolid(new Rect(center.x - length * 0.5f, center.y - thickness * 0.5f, length, thickness), color);
            GUI.matrix = oldMatrix;
        }

        private static void DrawSolid(Rect rect, Color color)
        {
            var previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }
    }
}
