using System;
using System.Collections.Generic;
using EFT;
using EFT.Ballistics;
using EFT.HealthSystem;
using UnityEngine;

namespace Dizzlow.ImpactCue
{
    internal enum ImpactKind
    {
        Body,
        Armor,
        Head,
        Kill
    }

    internal sealed class HitPulse
    {
        public float Started;
        public ImpactKind Kind;
        public bool WasAiming;
    }

    internal sealed class FloatingDamageEntry
    {
        public float Started;
        public int VictimId;
        public float Damage;
        public ImpactKind Kind;
        public float HorizontalOffset;
        public float HorizontalDrift;
        public int Sequence;
    }

    internal sealed class KillFeedEntry
    {
        public float Started;
        public string Killer;
        public string Victim;
        public string WeaponShortName;
        public float DistanceMeters;
        public bool Headshot;
        public bool LocalKill;
    }

    internal sealed class LastHitRecord
    {
        public float Time;
        public float Damage;
        public EBodyPart BodyPart;
        public bool HasBodyPart;
        public string WeaponShortName;
        public float DistanceMeters;
    }

    internal static class CombatRuntime
    {
        private static readonly List<KillFeedEntry> Feed = new List<KillFeedEntry>();
        private static readonly List<FloatingDamageEntry> FloatingDamage = new List<FloatingDamageEntry>();
        private static readonly Dictionary<int, LastHitRecord> LastHits = new Dictionary<int, LastHitRecord>();
        private static readonly Dictionary<int, float> RecentKills = new Dictionary<int, float>();

        private static int _lastHitVictim;
        private static float _lastHitDamage;
        private static float _lastHitAt;
        private static int _damageSequence;

        internal static HitPulse CurrentHit { get; private set; }

        internal static void Reset()
        {
            Feed.Clear();
            FloatingDamage.Clear();
            LastHits.Clear();
            RecentKills.Clear();
            CurrentHit = null;
            _lastHitVictim = 0;
            _lastHitDamage = 0f;
            _lastHitAt = -100f;
            _damageSequence = 0;
        }

        internal static void ReportHit(Player victim, DamageInfo info, EBodyPart bodyPart, bool hasBodyPart, bool lethal)
        {
            if (victim == null)
                return;

            var now = Plugin.HudTime;
            var victimId = victim.GetInstanceID();

            // A derived/base pair can both surface the same EFT damage call. Do not double-report it.
            if (_lastHitVictim == victimId && Math.Abs(_lastHitDamage - info.Damage) < 0.001f && now - _lastHitAt < 0.025f)
                return;

            _lastHitVictim = victimId;
            _lastHitDamage = info.Damage;
            _lastHitAt = now;

            var weaponShortName = CombatIntrospection.GetWeaponDisplayName(info.Weapon);
            var distanceMeters = CombatIntrospection.GetDistanceMeters(info.Player, victim);

            LastHits[victimId] = new LastHitRecord
            {
                Time = now,
                Damage = info.Damage,
                BodyPart = bodyPart,
                HasBodyPart = hasBodyPart,
                WeaponShortName = weaponShortName,
                DistanceMeters = distanceMeters
            };

            var armorHit = info.DidArmorDamage > 0.001f || info.ArmorDamage > 0.001f;
            var headshot = hasBodyPart && bodyPart == EBodyPart.Head;
            var markerKind = lethal ? ImpactKind.Kill : headshot ? ImpactKind.Head : armorHit ? ImpactKind.Armor : ImpactKind.Body;
            var damageKind = headshot ? ImpactKind.Head : lethal ? ImpactKind.Kill : armorHit ? ImpactKind.Armor : ImpactKind.Body;

            CurrentHit = new HitPulse
            {
                Started = now,
                Kind = markerKind,
                WasAiming = CombatIntrospection.IsAiming(info.Player)
            };

            var damage = Math.Max(0f, info.Damage);
            var combined = false;
            if (Plugin.CombineRapidHits.Value && FloatingDamage.Count > 0)
            {
                var previous = FloatingDamage[FloatingDamage.Count - 1];
                var mergeWindow = Math.Max(0.01f, Plugin.DamageMergeWindow.Value);
                if (previous.VictimId == victimId && now - previous.Started <= mergeWindow)
                {
                    previous.Damage += damage;
                    previous.Started = now;
                    previous.Kind = StrongerImpact(previous.Kind, damageKind);
                    combined = true;
                }
            }

            if (!combined)
            {
                var spreadPattern = new[] { -10f, 8f, -3f, 14f, -15f, 4f };
                var driftPattern = new[] { -4f, 3f, 2f, -3f, 5f, -2f };
                var sequence = _damageSequence++;
                var pattern = sequence % spreadPattern.Length;
                FloatingDamage.Add(new FloatingDamageEntry
                {
                    Started = now,
                    VictimId = victimId,
                    Damage = damage,
                    Kind = damageKind,
                    HorizontalOffset = spreadPattern[pattern],
                    HorizontalDrift = driftPattern[pattern],
                    Sequence = sequence
                });
            }

            var damageLimit = Plugin.MaxActiveDamageNumbers != null
                ? Math.Max(4, Plugin.MaxActiveDamageNumbers.Value)
                : 24;
            while (FloatingDamage.Count > damageLimit)
                FloatingDamage.RemoveAt(0);
        }


        private static ImpactKind StrongerImpact(ImpactKind current, ImpactKind incoming)
        {
            if (current == ImpactKind.Kill || incoming == ImpactKind.Kill)
                return ImpactKind.Kill;
            if (current == ImpactKind.Head || incoming == ImpactKind.Head)
                return ImpactKind.Head;
            if (current == ImpactKind.Armor || incoming == ImpactKind.Armor)
                return ImpactKind.Armor;
            return ImpactKind.Body;
        }

        internal static bool WasRecentlyHitByLocal(Player victim)
        {
            if (victim == null)
                return false;

            if (!LastHits.TryGetValue(victim.GetInstanceID(), out var hit))
                return false;

            return Plugin.HudTime - hit.Time <= 2.0f;
        }

        internal static void ReportKill(Player victim, object aggressor, EBodyPart bodyPart, bool hasBodyPart, bool localKill)
        {
            if (victim == null)
                return;

            var now = Plugin.HudTime;
            var victimId = victim.GetInstanceID();

            if (RecentKills.TryGetValue(victimId, out var previous) && now - previous < 1.0f)
                return;

            RecentKills[victimId] = now;

            LastHits.TryGetValue(victimId, out var lastHit);
            var headshot = hasBodyPart
                ? bodyPart == EBodyPart.Head
                : lastHit != null && lastHit.HasBodyPart && lastHit.BodyPart == EBodyPart.Head;

            var killerName = CombatIntrospection.GetActorName(aggressor);
            if (string.IsNullOrWhiteSpace(killerName) && localKill)
                killerName = "YOU";

            var victimName = CombatIntrospection.GetActorName(victim);
            var weaponShortName = lastHit?.WeaponShortName;
            var distance = lastHit?.DistanceMeters ?? CombatIntrospection.GetDistanceMeters(aggressor, victim);

            Feed.Insert(0, new KillFeedEntry
            {
                Started = now,
                Killer = string.IsNullOrWhiteSpace(killerName) ? "UNKNOWN" : killerName,
                Victim = string.IsNullOrWhiteSpace(victimName) ? "UNKNOWN" : victimName,
                WeaponShortName = string.IsNullOrWhiteSpace(weaponShortName) ? "WEAPON" : weaponShortName,
                DistanceMeters = distance,
                Headshot = headshot,
                LocalKill = localKill
            });

            while (Feed.Count > 20)
                Feed.RemoveAt(Feed.Count - 1);

            if (localKill)
            {
                CurrentHit = new HitPulse
                {
                    Started = now,
                    Kind = ImpactKind.Kill,
                    WasAiming = CombatIntrospection.IsAiming(aggressor)
                };
            }
        }

        internal static IReadOnlyList<KillFeedEntry> GetVisibleFeed(float lifetime, int maxEntries)
        {
            var now = Plugin.HudTime;
            for (var i = Feed.Count - 1; i >= 0; i--)
            {
                if (now - Feed[i].Started > lifetime)
                    Feed.RemoveAt(i);
            }

            if (Feed.Count <= maxEntries)
                return Feed;

            return Feed.GetRange(0, maxEntries);
        }

        internal static IReadOnlyList<FloatingDamageEntry> GetVisibleFloatingDamage(float lifetime)
        {
            var now = Plugin.HudTime;
            for (var i = FloatingDamage.Count - 1; i >= 0; i--)
            {
                if (now - FloatingDamage[i].Started > lifetime)
                    FloatingDamage.RemoveAt(i);
            }

            return FloatingDamage;
        }
    }
}
