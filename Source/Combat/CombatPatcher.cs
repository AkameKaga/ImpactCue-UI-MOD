using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using EFT;
using EFT.Ballistics;
using EFT.HealthSystem;
using HarmonyLib;

namespace Dizzlow.ImpactCue
{
    internal static class CombatPatcher
    {
        private const BindingFlags DeclaredInstance = BindingFlags.Instance | BindingFlags.Public |
                                                      BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        internal static void Apply(Harmony harmony)
        {
            var damagePostfix = new HarmonyMethod(typeof(CombatPatcher).GetMethod(
                nameof(DamagePostfix), BindingFlags.Static | BindingFlags.NonPublic));
            var killPostfix = new HarmonyMethod(typeof(CombatPatcher).GetMethod(
                nameof(KillPostfix), BindingFlags.Static | BindingFlags.NonPublic));

            var damagePatched = 0;
            var killPatched = 0;

            foreach (var type in SafeGetTypes(typeof(Player).Assembly))
            {
                if (type == null || !typeof(Player).IsAssignableFrom(type))
                    continue;

                foreach (var method in type.GetMethods(DeclaredInstance))
                {
                    try
                    {
                        if (method.Name == "ApplyDamageInfo")
                        {
                            harmony.CreateProcessor(method).AddPostfix(damagePostfix).Patch();
                            damagePatched++;
                        }
                        else if (method.Name == "OnBeenKilledByAggressor")
                        {
                            harmony.CreateProcessor(method).AddPostfix(killPostfix).Patch();
                            killPatched++;
                        }
                    }
                    catch (Exception ex)
                    {
                        Plugin.Log?.LogWarning($"ImpactCue: could not patch {type.FullName}.{method.Name}: {ex.Message}");
                    }
                }
            }

            Plugin.Log?.LogInfo($"ImpactCue combat hooks ready: damage={damagePatched}, kills={killPatched}");
        }

        private static IEnumerable<Type> SafeGetTypes(Assembly assembly)
        {
            try
            {
                return assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                return ex.Types.Where(x => x != null);
            }
        }

        private static void DamagePostfix(object __instance, object[] __args)
        {
            if (!Plugin.ImpactCueEnabled.Value)
                return;

            if (!( __instance is Player victim) || __args == null)
                return;

            var foundDamage = false;
            var info = default(DamageInfo);
            var part = default(EBodyPart);
            var foundPart = false;
            IHealthController healthController = null;

            for (var i = 0; i < __args.Length; i++)
            {
                var arg = __args[i];
                if (!foundDamage && arg is DamageInfo damageInfo)
                {
                    info = damageInfo;
                    foundDamage = true;
                    continue;
                }

                if (!foundPart && arg is EBodyPart bodyPart)
                {
                    part = bodyPart;
                    foundPart = true;
                    continue;
                }

                if (healthController == null && arg is IHealthController controller)
                    healthController = controller;
            }

            if (!foundDamage || info.Player == null)
                return;

            // DamageInfo.Player is a bridge in current EFT builds. Resolve it without a framework dependency.
            if (!CombatIntrospection.IsLocalActor(info.Player))
                return;

            // ImpactCue is enemy feedback only; never show a marker for local-player self damage.
            if (victim.IsYourPlayer)
                return;

            var lethal = healthController != null && !healthController.IsAlive;
            CombatRuntime.ReportHit(victim, info, part, foundPart, lethal);
        }

        private static void KillPostfix(object __instance, object[] __args)
        {
            if (!Plugin.ImpactCueEnabled.Value)
                return;

            if (!( __instance is Player victim))
                return;

            object aggressor = null;
            var part = default(EBodyPart);
            var foundPart = false;

            if (__args != null)
            {
                foreach (var arg in __args)
                {
                    if (!foundPart && arg is EBodyPart bodyPart)
                    {
                        part = bodyPart;
                        foundPart = true;
                        continue;
                    }

                    if (aggressor == null && CombatIntrospection.LooksLikeActor(arg))
                        aggressor = arg;
                }
            }

            var localKill = CombatIntrospection.IsLocalActor(aggressor) || CombatRuntime.WasRecentlyHitByLocal(victim);
            if (Plugin.OwnKillsOnly.Value && !localKill)
                return;

            CombatRuntime.ReportKill(victim, aggressor, part, foundPart, localKill);
        }
    }
}
