using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dizzlow.ImpactCue
{
    internal static partial class ImpactGui
    {
        private static void DrawFloatingDamage(bool editing)
        {
            var lifetime = Math.Max(0.20f, Plugin.DamageFloatDuration.Value);
            var entries = CombatRuntime.GetVisibleFloatingDamage(lifetime);
            var hasEntries = entries != null && entries.Count > 0;
            if (!editing && !hasEntries)
                return;

            var scale = Mathf.Clamp(Screen.height / 1080f, 0.70f, 1.60f)
                        * Plugin.DamageScale.Value * Plugin.GlobalHudScale.Value;
            var origin = new Vector2(
                Mathf.Clamp01(Plugin.DamageAnchorX.Value) * Screen.width,
                Mathf.Clamp01(Plugin.DamageAnchorY.Value) * Screen.height);

            _damageStyle.fontSize = Mathf.RoundToInt(12.5f * scale);

            if (editing)
            {
                var previewColor = WithAlpha(Plugin.DamageColor.Value, 0.95f);
                var previewRect = new Rect(origin.x - 35f * scale, origin.y - 11f * scale, 70f * scale, 22f * scale);
                DrawLabelWithShadow(previewRect, "74", _damageStyle, previewColor, 0.95f, 1.1f * scale);
                HandleDamageDrag(new Rect(origin.x - 42f * scale, origin.y - 20f * scale, 84f * scale, 40f * scale));
                DrawElementLabel(origin + new Vector2(0f, -28f * scale), "FLOATING DAMAGE", scale);
            }

            if (!Plugin.ShowDamageNumber.Value || !hasEntries)
                return;

            var occupied = new List<Rect>();
            for (var i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                var age = Plugin.HudTime - entry.Started;
                if (age < 0f || age > lifetime || entry.Damage <= 0.01f)
                    continue;

                var t = Mathf.Clamp01(age / lifetime);
                var ease = 1f - Mathf.Pow(1f - t, 2.25f);
                var alpha = Plugin.DamageFadeOut.Value ? Mathf.Clamp01((1f - t) * 1.35f) : 1f;
                var rise = Plugin.DamageFloatRise.Value * scale;

                var x = origin.x;
                switch (Plugin.DamageSpreadMode.Value)
                {
                    case DamageSpreadPattern.Smart:
                        x += entry.HorizontalOffset * scale + entry.HorizontalDrift * ease * scale;
                        break;
                    case DamageSpreadPattern.Alternating:
                    {
                        var direction = (entry.Sequence & 1) == 0 ? -1f : 1f;
                        var lane = 6f + (entry.Sequence % 3) * 5f;
                        x += direction * lane * scale;
                        break;
                    }
                }

                var y = origin.y - rise * ease;
                var textValue = Plugin.DamageShowDecimal.Value ? entry.Damage.ToString("0.0") : Math.Round(entry.Damage).ToString("0");
                var baseColor = entry.Kind == ImpactKind.Head ? Plugin.HeadshotDamageColor.Value : Plugin.DamageColor.Value;
                var color = WithAlpha(baseColor, alpha);

                var measured = _damageStyle.CalcSize(new GUIContent(textValue));
                var collisionWidth = Mathf.Clamp(measured.x + 10f * scale, 26f * scale, 76f * scale);
                var collisionHeight = Math.Max(18f * scale, measured.y + 3f * scale);
                var collisionRect = new Rect(x - collisionWidth * 0.5f, y - collisionHeight * 0.5f, collisionWidth, collisionHeight);

                if (Plugin.PreventDamageOverlap.Value && Plugin.DamageSpreadMode.Value != DamageSpreadPattern.None)
                    collisionRect = ResolveDamageCollision(collisionRect, occupied, entry.Sequence, scale);

                occupied.Add(collisionRect);
                var drawRect = new Rect(collisionRect.center.x - 35f * scale, collisionRect.center.y - 10f * scale,
                    70f * scale, 22f * scale);

                DrawLabelWithShadow(drawRect, textValue, _damageStyle, color, alpha, 1.1f * scale);
            }
        }

        private static Rect ResolveDamageCollision(Rect desired, List<Rect> occupied, int sequence, float scale)
        {
            var padding = Math.Max(0f, Plugin.DamageMinimumSeparation.Value) * scale;
            if (!OverlapsAny(desired, occupied, padding))
                return desired;

            var maxOffset = Math.Max(8f * scale, Plugin.DamageMaximumOffset.Value * scale);
            var stepX = Math.Max(10f * scale, desired.width * 0.72f + padding);
            var stepY = Math.Max(8f * scale, desired.height * 0.72f + padding);
            var mode = Plugin.DamageSpreadMode.Value;

            if (mode == DamageSpreadPattern.Vertical)
            {
                for (var i = 1; i <= 16; i++)
                {
                    var offsetY = -Math.Min(maxOffset, stepY * i);
                    var candidate = new Rect(desired.x, desired.y + offsetY, desired.width, desired.height);
                    if (!OverlapsAny(candidate, occupied, padding))
                        return candidate;
                    if (Math.Abs(offsetY) >= maxOffset - 0.5f)
                        break;
                }
                return new Rect(desired.x, desired.y - maxOffset, desired.width, desired.height);
            }

            if (mode == DamageSpreadPattern.Alternating)
            {
                for (var i = 1; i <= 16; i++)
                {
                    var direction = ((sequence + i) & 1) == 0 ? 1f : -1f;
                    var dx = direction * Math.Min(maxOffset, stepX * (0.65f + i * 0.38f));
                    var dy = -Math.Min(maxOffset * 0.55f, stepY * ((i - 1) / 2f));
                    var magnitude = Mathf.Sqrt(dx * dx + dy * dy);
                    if (magnitude > maxOffset)
                    {
                        var ratio = maxOffset / Math.Max(0.001f, magnitude);
                        dx *= ratio;
                        dy *= ratio;
                    }

                    var candidate = new Rect(desired.x + dx, desired.y + dy, desired.width, desired.height);
                    if (!OverlapsAny(candidate, occupied, padding))
                        return candidate;
                }

                return new Rect(desired.x, desired.y - maxOffset, desired.width, desired.height);
            }

            // Smart: test compact nearby slots in a stable order and never let the label
            // fly farther than Maximum Damage Offset.
            var directionSign = (sequence & 1) == 0 ? 1f : -1f;
            var candidates = new[]
            {
                new Vector2(directionSign * stepX, -stepY * 0.25f),
                new Vector2(-directionSign * stepX, -stepY * 0.25f),
                new Vector2(directionSign * stepX * 1.30f, -stepY * 0.85f),
                new Vector2(-directionSign * stepX * 1.30f, -stepY * 0.85f),
                new Vector2(0f, -stepY * 1.45f),
                new Vector2(directionSign * stepX * 1.70f, -stepY * 1.35f),
                new Vector2(-directionSign * stepX * 1.70f, -stepY * 1.35f),
                new Vector2(0f, -stepY * 2.10f)
            };

            for (var i = 0; i < candidates.Length; i++)
            {
                var offset = candidates[i];
                var magnitude = offset.magnitude;
                if (magnitude > maxOffset)
                    offset *= maxOffset / Math.Max(0.001f, magnitude);

                var candidate = new Rect(desired.x + offset.x, desired.y + offset.y, desired.width, desired.height);
                if (!OverlapsAny(candidate, occupied, padding))
                    return candidate;
            }

            var fallbackStep = Math.Max(6f * scale, desired.height + padding);
            for (var i = 1; i <= 16; i++)
            {
                var offsetY = -Math.Min(maxOffset, fallbackStep * i);
                var candidate = new Rect(desired.x, desired.y + offsetY, desired.width, desired.height);
                if (!OverlapsAny(candidate, occupied, padding))
                    return candidate;
                if (Math.Abs(offsetY) >= maxOffset - 0.5f)
                    break;
            }

            return new Rect(desired.x, desired.y - maxOffset, desired.width, desired.height);
        }

        private static bool OverlapsAny(Rect rect, List<Rect> occupied, float padding)
        {
            var halfPadding = padding * 0.5f;
            var expanded = new Rect(rect.x - halfPadding, rect.y - halfPadding,
                rect.width + padding, rect.height + padding);

            for (var i = 0; i < occupied.Count; i++)
            {
                var other = occupied[i];
                var expandedOther = new Rect(other.x - halfPadding, other.y - halfPadding,
                    other.width + padding, other.height + padding);
                if (expanded.Overlaps(expandedOther))
                    return true;
            }

            return false;
        }

    }
}
