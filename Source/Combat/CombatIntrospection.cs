using System;
using System.Reflection;
using EFT;
using UnityEngine;

namespace Dizzlow.ImpactCue
{
    internal static partial class CombatIntrospection
    {
        private const BindingFlags AnyInstance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        internal static bool LooksLikeActor(object value)
        {
            if (value == null)
                return false;

            if (value is Player)
                return true;

            var type = value.GetType();
            return type.GetProperty("IsYourPlayer", AnyInstance) != null ||
                   type.GetProperty("Profile", AnyInstance) != null ||
                   type.GetProperty("iPlayer", AnyInstance) != null;
        }

        internal static bool IsLocalActor(object value)
        {
            if (value == null)
                return false;

            if (value is Player player)
                return player.IsYourPlayer;

            try
            {
                var prop = value.GetType().GetProperty("IsYourPlayer", AnyInstance);
                if (prop != null && prop.PropertyType == typeof(bool))
                    return (bool)prop.GetValue(value, null);

                var inner = ReadMember(value, "iPlayer");
                if (inner != null && !ReferenceEquals(inner, value))
                    return IsLocalActor(inner);
            }
            catch
            {
                // ignored
            }

            return false;
        }

        internal static bool IsAiming(object actor)
        {
            return TryReadAiming(actor, 0);
        }

        private static bool TryReadAiming(object instance, int depth)
        {
            if (instance == null || depth > 5)
                return false;

            try
            {
                foreach (var name in new[] { "IsAiming", "Aiming", "IsScoped", "IsInScope" })
                {
                    var value = ReadMember(instance, name);
                    if (value is bool state)
                        return state;
                }

                // EFT commonly exposes ADS state through ProceduralWeaponAnimation.
                // Reflection keeps this standalone and resilient to minor SPT type changes.
                foreach (var name in new[]
                {
                    "ProceduralWeaponAnimation",
                    "WeaponAnimation",
                    "HandsController",
                    "FirearmController",
                    "Controller",
                    "iPlayer",
                    "Player"
                })
                {
                    var inner = ReadMember(instance, name);
                    if (inner != null && !ReferenceEquals(inner, instance) && TryReadAiming(inner, depth + 1))
                        return true;
                }
            }
            catch
            {
                // Best-effort detection. If the current EFT build exposes no known ADS member,
                // default to false so the normal hit marker is not accidentally suppressed.
            }

            return false;
        }

        internal static string GetActorName(object actor)
        {
            if (actor == null)
                return string.Empty;

            try
            {
                var inner = ReadMember(actor, "iPlayer");
                if (inner != null && !ReferenceEquals(inner, actor))
                {
                    var innerName = GetActorName(inner);
                    if (!string.IsNullOrWhiteSpace(innerName))
                        return innerName;
                }

                var profile = ReadMember(actor, "Profile");
                var nickname = ReadString(profile, "Nickname", "Name");
                if (!string.IsNullOrWhiteSpace(nickname))
                    return nickname;
            }
            catch
            {
                // ignored
            }

            var direct = ReadString(actor, "Nickname", "PlayerName", "Name");
            if (!string.IsNullOrWhiteSpace(direct))
                return direct;

            if (IsLocalActor(actor))
                return "YOU";

            return actor.GetType().Name;
        }

        internal static float GetDistanceMeters(object attacker, object victim)
        {
            if (!TryGetPosition(attacker, out var a) || !TryGetPosition(victim, out var b))
                return -1f;

            var distance = Vector3.Distance(a, b);
            return float.IsNaN(distance) || float.IsInfinity(distance) ? -1f : Math.Max(0f, distance);
        }

        private static bool TryGetPosition(object actor, out Vector3 position, int depth = 0)
        {
            position = default;
            if (actor == null || depth > 5)
                return false;

            try
            {
                if (actor is Component component)
                {
                    position = component.transform.position;
                    return true;
                }

                if (actor is GameObject gameObject)
                {
                    position = gameObject.transform.position;
                    return true;
                }

                var direct = ReadMember(actor, "Position");
                if (direct is Vector3 vector)
                {
                    position = vector;
                    return true;
                }

                var transformValue = ReadMember(actor, "Transform");
                if (transformValue is Transform transform)
                {
                    position = transform.position;
                    return true;
                }

                foreach (var memberName in new[] { "iPlayer", "Player", "Owner", "Character" })
                {
                    var inner = ReadMember(actor, memberName);
                    if (inner != null && !ReferenceEquals(inner, actor) && TryGetPosition(inner, out position, depth + 1))
                        return true;
                }
            }
            catch
            {
                // best-effort reflection path
            }

            return false;
        }

        private static object ReadMember(object instance, string name)
        {
            if (instance == null)
                return null;

            var type = instance.GetType();
            var prop = type.GetProperty(name, AnyInstance);
            if (prop != null)
                return prop.GetValue(instance, null);

            var field = type.GetField(name, AnyInstance);
            return field?.GetValue(instance);
        }

        private static string ReadText(object instance, params string[] names)
        {
            if (instance == null)
                return string.Empty;

            foreach (var name in names)
            {
                try
                {
                    var value = ReadMember(instance, name);
                    if (value != null)
                    {
                        var text = value.ToString();
                        if (!string.IsNullOrWhiteSpace(text))
                            return text;
                    }
                }
                catch
                {
                    // Try the next candidate.
                }
            }

            return string.Empty;
        }

        private static string ReadString(object instance, params string[] names)
        {
            if (instance == null)
                return string.Empty;

            foreach (var name in names)
            {
                try
                {
                    var value = ReadMember(instance, name);
                    if (value is string text && !string.IsNullOrWhiteSpace(text))
                        return text;
                }
                catch
                {
                    // Try the next candidate.
                }
            }

            return string.Empty;
        }
    }
}
