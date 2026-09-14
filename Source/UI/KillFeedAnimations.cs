using System;
using UnityEngine;

namespace Dizzlow.ImpactCue
{
    internal static partial class ImpactGui
    {
        private static VictimHighlightState GetVictimHighlight(float age)
        {
            var state = new VictimHighlightState
            {
                AlphaMultiplier = 1f,
                FlashAmount = 0f,
                BracketAlpha = 0f
            };

            if (Plugin.VictimHighlight.Value == VictimHighlightStyle.None)
                return state;

            var speed = Mathf.Clamp(Plugin.FeedAnimationSpeed.Value, 0.50f, 2.00f);
            var scaledAge = age * speed;
            const float start = 0.12f;
            var duration = Math.Max(0.05f, Plugin.VictimHighlightDuration.Value);
            if (scaledAge < start || scaledAge >= start + duration)
                return state;

            var phase = Mathf.Clamp01((scaledAge - start) / duration);
            var strength = Mathf.Clamp01(Plugin.VictimPulseStrength.Value);

            switch (Plugin.VictimHighlight.Value)
            {
                case VictimHighlightStyle.Pulse:
                    state.AlphaMultiplier = GetVictimPulse(scaledAge, start, duration);
                    break;

                case VictimHighlightStyle.Flash:
                    state.FlashAmount = strength * (1f - Smooth01(phase));
                    break;

                case VictimHighlightStyle.Flicker:
                {
                    var step = Mathf.FloorToInt((scaledAge - start) * Mathf.Clamp(Plugin.VictimFlickerSpeed.Value, 4f, 30f));
                    var lit = ((step * 37 + 11) % 7) >= 3;
                    state.AlphaMultiplier = lit ? 1f : Mathf.Clamp01(1f - strength * 0.94f);
                    break;
                }

                case VictimHighlightStyle.BracketBlink:
                {
                    var count = Mathf.Clamp(Plugin.VictimPulseCount.Value, 1, 6);
                    var oscillation = Mathf.Abs(Mathf.Sin(phase * Mathf.PI * count));
                    state.BracketAlpha = Mathf.Clamp01(strength * Mathf.Pow(oscillation, 0.28f));
                    break;
                }
            }

            return state;
        }

        private static float GetVictimPulse(float age, float pulseStart, float pulseDuration)
        {
            var strength = Mathf.Clamp01(Plugin.VictimPulseStrength.Value);
            if (strength <= 0.001f || age < pulseStart || age >= pulseStart + pulseDuration)
                return 1f;

            var phase = Mathf.Clamp01((age - pulseStart) / pulseDuration);
            var count = Mathf.Clamp(Plugin.VictimPulseCount.Value, 1, 6);
            var oscillation = Mathf.Abs(Mathf.Sin(phase * Mathf.PI * count));
            var strobe = Mathf.Pow(oscillation, 0.28f);
            var effectiveStrength = Mathf.Clamp01(strength * 1.80f);
            var envelope = 1f - 0.10f * phase;
            return Mathf.Clamp01(1f - effectiveStrength * envelope * strobe);
        }

        private static float EaseOutBack(float value)
        {
            value = Mathf.Clamp01(value);
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            var x = value - 1f;
            return 1f + c3 * x * x * x + c1 * x * x;
        }

        private static float Smooth01(float value)
        {
            value = Mathf.Clamp01(value);
            return value * value * (3f - 2f * value);
        }

        private static float EaseOutCubic(float value)
        {
            value = Mathf.Clamp01(value);
            var inverse = 1f - value;
            return 1f - inverse * inverse * inverse;
        }

    }
}
