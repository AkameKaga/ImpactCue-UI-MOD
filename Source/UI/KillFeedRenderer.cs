using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dizzlow.ImpactCue
{
    internal static partial class ImpactGui
    {
        private static void DrawKillFeed(bool editing)
        {
            var lifetime = Math.Max(0.5f, Plugin.FeedDuration.Value);
            var maxEntries = Math.Max(1, Plugin.MaxFeedEntries.Value);
            var entries = CombatRuntime.GetVisibleFeed(lifetime, maxEntries);
            var hasEntries = entries != null && entries.Count > 0;

            var screenScale = GetScreenScale();
            var scale = Mathf.Clamp(Screen.height / 1080f, 0.72f, 1.55f)
                        * Plugin.FeedScale.Value * Plugin.GlobalHudScale.Value;
            var width = GetFeedWidth(scale, entries, editing);
            var rowHeight = 22f * scale;
            var gap = Plugin.FeedEntrySpacing.Value * scale;
            var visibleRows = hasEntries ? entries.Count : (editing ? 1 : 0);
            var rowCountForBounds = Math.Max(1, visibleRows);
            var rowsHeight = rowCountForBounds * rowHeight + Math.Max(0, rowCountForBounds - 1) * gap;

            var persistentHeader = Plugin.FeedHeaderMode.Value == KillFeedHeaderMode.Always;
            var editOnlyHeader = editing && Plugin.FeedHeaderMode.Value == KillFeedHeaderMode.EditModeOnly;
            var headerHeight = 18f * scale;
            var headerSpacing = Plugin.FeedHeaderSpacing.Value * scale;

            // EditModeOnly is intentionally an overlay above the feed instead of part of the
            // anchored layout. This keeps the first real row at exactly the same Y position
            // when edit mode is turned off. Always mode is part of the normal layout.
            var persistentHeaderBlock = persistentHeader ? headerHeight + headerSpacing : 0f;
            var totalHeight = rowsHeight + persistentHeaderBlock;

            var basePosition = GetFeedBasePosition(width, totalHeight, screenScale);
            var baseX = basePosition.x;
            var baseY = basePosition.y;
            var bounds = new Rect(baseX, baseY, width, Math.Max(rowHeight, totalHeight));

            if (editing)
            {
                HandleFeedDrag(bounds, width, totalHeight, screenScale);
                basePosition = GetFeedBasePosition(width, totalHeight, screenScale);
                baseX = basePosition.x;
                baseY = basePosition.y;
                bounds = new Rect(baseX, baseY, width, Math.Max(rowHeight, totalHeight));
            }

            var entriesY = baseY + persistentHeaderBlock;
            if (persistentHeader)
            {
                _editorHintStyle.fontSize = Mathf.RoundToInt(9.5f * scale);
                _editorHintStyle.normal.textColor = WithAlpha(Color.white, editing ? 0.62f : 0.48f);
                GUI.Label(new Rect(baseX, baseY, width, headerHeight), "KILL FEED", _editorHintStyle);
            }
            else if (editOnlyHeader)
            {
                _editorHintStyle.fontSize = Mathf.RoundToInt(9.5f * scale);
                _editorHintStyle.normal.textColor = WithAlpha(Color.white, 0.62f);
                var headerY = Math.Max(0f, baseY - headerSpacing - headerHeight);
                GUI.Label(new Rect(baseX, headerY, width, headerHeight), "KILL FEED", _editorHintStyle);
            }
            else if (editing)
            {
                DrawElementLabel(new Vector2(bounds.center.x, Math.Max(10f, bounds.y - 10f * scale)), "KILL FEED", scale);
            }

            if (editing && !hasEntries)
            {
                var preview = new KillFeedEntry
                {
                    Killer = "DIZZLOW",
                    Victim = "SCAV",
                    WeaponShortName = "M4A1",
                    DistanceMeters = 42f,
                    Headshot = true,
                    LocalKill = true,
                    Started = Plugin.HudTime
                };

                // Loop the selected preset while editing so animation/highlight changes can
                // be judged without scoring a real kill after each F12 adjustment.
                var previewCycle = 2.2f;
                var previewAge = Mathf.Repeat(Plugin.HudTime, previewCycle);
                GetFeedAnimation(previewAge, previewCycle, scale, out var previewAlpha, out var previewOffsetX,
                    out var previewOffsetY, out var previewScale, out var previewVictimReveal);
                var previewHighlight = GetVictimHighlight(previewAge);
                previewHighlight.AlphaMultiplier *= previewVictimReveal;
                var previewRect = new Rect(baseX + previewOffsetX, entriesY + previewOffsetY, width, rowHeight);
                DrawFeedRowAnimated(previewRect, preview, previewAlpha, scale, previewHighlight, previewScale);
            }

            if (!Plugin.EnableKillFeed.Value || !hasEntries)
                return;

            for (var i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                var age = Plugin.HudTime - entry.Started;
                GetFeedAnimation(age, lifetime, scale, out var alpha, out var offsetX, out var offsetY,
                    out var rowScale, out var victimReveal);
                if (alpha <= 0f)
                    continue;

                var highlight = GetVictimHighlight(age);
                highlight.AlphaMultiplier *= victimReveal;
                var rect = new Rect(baseX + offsetX, entriesY + i * (rowHeight + gap) + offsetY, width, rowHeight);
                DrawFeedRowAnimated(rect, entry, alpha, scale, highlight, rowScale);
            }
        }

        private static void GetFeedAnimation(float age, float lifetime, float scale,
            out float alpha, out float offsetX, out float offsetY, out float rowScale,
            out float victimRevealMultiplier)
        {
            var speed = Mathf.Clamp(Plugin.FeedAnimationSpeed.Value, 0.50f, 2.00f);
            var fadeDuration = Math.Max(0.05f, Plugin.FeedFadeDuration.Value);
            var fadeOut = Mathf.Clamp01((lifetime - age) / fadeDuration);

            offsetX = 0f;
            offsetY = 0f;
            rowScale = 1f;
            victimRevealMultiplier = 1f;

            var introAlpha = 1f;

            switch (Plugin.FeedAnimationPreset.Value)
            {
                case KillFeedAnimationPreset.Slide:
                {
                    var intro = Mathf.Clamp01(age / (0.40f / speed));
                    offsetX = Mathf.Lerp(-130f * scale, 0f, EaseOutCubic(intro));
                    introAlpha = Mathf.Clamp01(age / (0.15f / speed));
                    break;
                }

                case KillFeedAnimationPreset.SlidePulse:
                {
                    var intro = Mathf.Clamp01(age / (0.44f / speed));
                    offsetX = Mathf.Lerp(-150f * scale, 0f, EaseOutCubic(intro));
                    introAlpha = Mathf.Clamp01(age / (0.15f / speed));
                    break;
                }

                case KillFeedAnimationPreset.Lift:
                {
                    var intro = Mathf.Clamp01(age / (0.34f / speed));
                    offsetY = Mathf.Lerp(28f * scale, 0f, EaseOutCubic(intro));
                    introAlpha = Mathf.Clamp01(age / (0.14f / speed));
                    break;
                }

                case KillFeedAnimationPreset.Snap:
                {
                    var intro = Mathf.Clamp01(age / (0.20f / speed));
                    offsetX = Mathf.Lerp(-26f * scale, 0f, EaseOutBack(intro));
                    rowScale = Mathf.Lerp(1.07f, 1f, EaseOutCubic(intro));
                    introAlpha = Mathf.Clamp01(age / (0.07f / speed));
                    break;
                }

                case KillFeedAnimationPreset.ReverseSlide:
                {
                    var intro = Mathf.Clamp01(age / (0.40f / speed));
                    offsetX = Mathf.Lerp(130f * scale, 0f, EaseOutCubic(intro));
                    introAlpha = Mathf.Clamp01(age / (0.15f / speed));
                    break;
                }

                case KillFeedAnimationPreset.Drop:
                {
                    var intro = Mathf.Clamp01(age / (0.34f / speed));
                    offsetY = Mathf.Lerp(-42f * scale, 0f, EaseOutBack(intro));
                    introAlpha = Mathf.Clamp01(age / (0.11f / speed));
                    break;
                }

                case KillFeedAnimationPreset.Shock:
                {
                    var intro = Mathf.Clamp01(age / (0.24f / speed));
                    offsetX = Mathf.Lerp(-18f * scale, 0f, EaseOutBack(intro));
                    rowScale = Mathf.Lerp(1.16f, 1f, EaseOutCubic(intro));
                    introAlpha = Mathf.Clamp01(age / (0.05f / speed));
                    break;
                }

                case KillFeedAnimationPreset.Stagger:
                {
                    var intro = Mathf.Clamp01(age / (0.34f / speed));
                    offsetX = Mathf.Lerp(-88f * scale, 0f, EaseOutCubic(intro));
                    introAlpha = Mathf.Clamp01(age / (0.10f / speed));
                    var victimReveal = Mathf.Clamp01((age * speed - 0.18f) / 0.16f);
                    victimRevealMultiplier = Smooth01(victimReveal);
                    break;
                }

                default:
                    introAlpha = Mathf.Clamp01(age / (0.16f / speed));
                    break;
            }

            alpha = Mathf.Min(Smooth01(introAlpha), fadeOut);
        }

        private static float GetFeedWidth(float scale, IReadOnlyList<KillFeedEntry> entries, bool editing)
        {
            var width = 0f;
            var elementGap = Math.Max(0f, Plugin.FeedElementSpacing.Value);
            if (Plugin.ShowKillerName.Value) width += 110f;
            if (Plugin.ShowWeaponName.Value) width += (width > 0f ? elementGap : 0f) + GetWeaponNameWidth(scale, entries, editing);
            if (Plugin.ShowVictimName.Value) width += (width > 0f ? elementGap : 0f) + GetVictimBaseWidth();
            if (Plugin.ShowDistance.Value) width += (width > 0f ? elementGap : 0f) + 42f;
            if (Plugin.ShowFeedHeadshotMarker.Value) width += (width > 0f ? elementGap : 0f) + 14f;
            return Math.Max(44f * scale, width * scale);
        }

        private static float GetVictimBaseWidth()
        {
            return Plugin.VictimHighlight.Value == VictimHighlightStyle.BracketBlink ? 130f : 112f;
        }

        private static float GetWeaponNameWidth(float scale, IReadOnlyList<KillFeedEntry> entries, bool editing)
        {
            _feedNameStyle.fontSize = Mathf.RoundToInt(11.2f * scale);
            var maxPixels = _feedNameStyle.CalcSize(new GUIContent(editing ? "M4A1" : "WEAPON")).x;

            if (entries != null)
            {
                for (var i = 0; i < entries.Count; i++)
                {
                    var weapon = string.IsNullOrWhiteSpace(entries[i].WeaponShortName) ? "WEAPON" : entries[i].WeaponShortName;
                    maxPixels = Math.Max(maxPixels, _feedNameStyle.CalcSize(new GUIContent(weapon)).x);
                }
            }

            return Mathf.Clamp(maxPixels / Math.Max(0.01f, scale) + 4f, 36f, 220f);
        }

        private static void DrawFeedRowAnimated(Rect rect, KillFeedEntry entry, float alpha, float scale,
            VictimHighlightState highlight, float rowScale)
        {
            rowScale = Mathf.Clamp(rowScale, 0.85f, 1.16f);
            if (Math.Abs(rowScale - 1f) < 0.001f)
            {
                DrawFeedRow(rect, entry, alpha, scale, highlight);
                return;
            }

            var previousMatrix = GUI.matrix;
            var pivot = new Vector2(rect.x, rect.center.y);
            GUIUtility.ScaleAroundPivot(new Vector2(rowScale, rowScale), pivot);
            DrawFeedRow(rect, entry, alpha, scale, highlight);
            GUI.matrix = previousMatrix;
        }

        private static void DrawFeedRow(Rect rect, KillFeedEntry entry, float alpha, float scale, VictimHighlightState highlight)
        {
            var killer = string.IsNullOrWhiteSpace(entry.Killer) ? "UNKNOWN" : entry.Killer;
            var victim = string.IsNullOrWhiteSpace(entry.Victim) ? "UNKNOWN" : entry.Victim;

            _feedNameStyle.fontSize = Mathf.RoundToInt(11.2f * scale);
            _feedDistanceStyle.fontSize = Mathf.RoundToInt(11.2f * scale);

            var killerColor = WithAlpha(Plugin.KillerNameColor.Value, alpha);
            var victimAlpha = alpha * Mathf.Clamp01(highlight.AlphaMultiplier);
            var victimBaseColor = Color.Lerp(Plugin.VictimNameColor.Value, Color.white, Mathf.Clamp01(highlight.FlashAmount));
            var victimColor = WithAlpha(victimBaseColor, victimAlpha);
            var weaponColor = WithAlpha(Plugin.WeaponNameColor.Value, alpha);
            var distanceColor = WithAlpha(Plugin.DistanceColor.Value, alpha);
            var headshotColor = WithAlpha(Plugin.HeadshotColor.Value, alpha);

            var x = rect.x;
            var hasPrevious = false;
            var elementGap = Math.Max(0f, Plugin.FeedElementSpacing.Value) * scale;

            if (Plugin.ShowKillerName.Value)
            {
                if (hasPrevious) x += elementGap;
                DrawLabelWithShadow(new Rect(x, rect.y, 110f * scale, rect.height), killer,
                    _feedNameStyle, killerColor, alpha, 1f * scale);
                x += 110f * scale;
                hasPrevious = true;
            }

            if (Plugin.ShowWeaponName.Value)
            {
                if (hasPrevious) x += elementGap;
                var weapon = string.IsNullOrWhiteSpace(entry.WeaponShortName) ? "WEAPON" : entry.WeaponShortName;
                var weaponWidth = GetWeaponTextWidth(weapon, scale);
                DrawLabelWithShadow(new Rect(x, rect.y, weaponWidth, rect.height), weapon,
                    _feedNameStyle, weaponColor, alpha, 1f * scale);
                x += weaponWidth;
                hasPrevious = true;
            }

            if (Plugin.ShowVictimName.Value)
            {
                if (hasPrevious) x += elementGap;

                if (Plugin.VictimHighlight.Value == VictimHighlightStyle.BracketBlink)
                {
                    var bracketWidth = 9f * scale;
                    var victimWidth = 112f * scale;
                    var bracketColor = WithAlpha(Plugin.VictimNameColor.Value, alpha * Mathf.Clamp01(highlight.BracketAlpha));
                    DrawLabelWithShadow(new Rect(x, rect.y, bracketWidth, rect.height), "<",
                        _feedNameStyle, bracketColor, alpha * highlight.BracketAlpha, 0.8f * scale);
                    DrawLabelWithShadow(new Rect(x + bracketWidth, rect.y, victimWidth, rect.height), victim,
                        _feedNameStyle, victimColor, victimAlpha, 1f * scale);
                    DrawLabelWithShadow(new Rect(x + bracketWidth + victimWidth, rect.y, bracketWidth, rect.height), ">",
                        _feedNameStyle, bracketColor, alpha * highlight.BracketAlpha, 0.8f * scale);
                    x += (112f + 18f) * scale;
                }
                else
                {
                    DrawLabelWithShadow(new Rect(x, rect.y, 112f * scale, rect.height), victim,
                        _feedNameStyle, victimColor, victimAlpha, 1f * scale);
                    x += 112f * scale;
                }

                hasPrevious = true;
            }

            if (Plugin.ShowDistance.Value)
            {
                if (hasPrevious) x += elementGap;
                var distance = entry.DistanceMeters >= 0f ? $"{Mathf.RoundToInt(entry.DistanceMeters)}m" : "--m";
                DrawLabelWithShadow(new Rect(x, rect.y, 42f * scale, rect.height), distance,
                    _feedDistanceStyle, distanceColor, alpha, 1f * scale);
                x += 42f * scale;
                hasPrevious = true;
            }

            if (Plugin.ShowFeedHeadshotMarker.Value)
            {
                if (hasPrevious) x += elementGap;
                if (entry.Headshot)
                    DrawHeadshotMarker(new Vector2(x + 7f * scale, rect.center.y), 5.0f * scale, headshotColor);
            }
        }

        private static float GetWeaponTextWidth(string weapon, float scale)
        {
            _feedNameStyle.fontSize = Mathf.RoundToInt(11.2f * scale);
            var pixels = _feedNameStyle.CalcSize(new GUIContent(weapon)).x + 4f * scale;
            return Mathf.Clamp(pixels, 36f * scale, 220f * scale);
        }

    }
}
