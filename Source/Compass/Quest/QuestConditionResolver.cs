using System;
using EFT.Quests;

namespace Dizzlow.ImpactCue
{
    internal static class QuestConditionResolver
    {
        internal sealed class Context
        {
            internal Func<string, bool> EmitZone;
            internal Func<string[], bool> EmitQuestItems;
            internal Func<string, bool> EmitExit;
            internal Func<Condition, bool> IsComplete;
            internal Func<Condition, bool> IsVisible;
            internal Func<Condition, bool> EmitCompatibilityFallback;
        }

        internal static bool Resolve(Condition condition, Context context, int depth = 0)
        {
            if (condition == null || context == null || depth > 8)
                return false;

            if (context.IsComplete != null && context.IsComplete(condition))
                return false;
            if (context.IsVisible != null && !context.IsVisible(condition))
                return false;

            var zone = condition.TryCast<ConditionZone>();
            if (zone != null)
            {
                var added = false;
                if (zone.zoneIds == null || context.EmitZone == null)
                    return false;

                for (var i = 0; i < zone.zoneIds.Length; i++)
                {
                    var zoneId = zone.zoneIds[i];
                    if (!string.IsNullOrWhiteSpace(zoneId))
                        added |= context.EmitZone(zoneId);
                }
                return added;
            }

            var flare = condition.TryCast<ConditionLaunchFlare>();
            if (flare != null)
                return context.EmitZone != null && context.EmitZone(flare.zoneID);

            var visit = condition.TryCast<ConditionVisitPlace>();
            if (visit != null)
                return context.EmitZone != null && context.EmitZone(visit.target);

            var inZone = condition.TryCast<ConditionInZone>();
            if (inZone != null)
            {
                var added = false;
                if (inZone.zoneIds == null || context.EmitZone == null)
                    return false;

                for (var i = 0; i < inZone.zoneIds.Length; i++)
                {
                    var zoneId = inZone.zoneIds[i];
                    if (!string.IsNullOrWhiteSpace(zoneId))
                        added |= context.EmitZone(zoneId);
                }
                return added;
            }

            var findItem = condition.TryCast<ConditionFindItem>();
            if (findItem != null)
            {
                if (findItem.target == null || findItem.target.Length == 0 || context.EmitQuestItems == null)
                    return false;

                var targets = new string[findItem.target.Length];
                for (var i = 0; i < findItem.target.Length; i++)
                    targets[i] = findItem.target[i];
                return context.EmitQuestItems(targets);
            }

            var exit = condition.TryCast<ConditionExitName>();
            if (exit != null)
                return !string.IsNullOrWhiteSpace(exit.exitName) &&
                       context.EmitExit != null && context.EmitExit(exit.exitName);

            var counter = condition.TryCast<ConditionCounterCreator>();
            if (counter != null)
            {
                var added = false;
                var nested = counter.Conditions;
                if (nested == null)
                    return false;

                for (var i = 0; i < nested.Count; i++)
                {
                    var child = nested[i];
                    if (child != null)
                        added |= Resolve(child, context, depth + 1);
                }
                return added;
            }

            return context.EmitCompatibilityFallback != null &&
                   context.EmitCompatibilityFallback(condition);
        }
    }
}
