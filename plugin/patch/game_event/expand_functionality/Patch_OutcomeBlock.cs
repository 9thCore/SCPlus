using HarmonyLib;
using SCPlus.general;
using SCPlus.general.access;
using SCPlus.plugin.func.game_event.expand;
using System.Collections.Generic;
using System.Linq;

namespace SCPlus.plugin.patch.game_event.expand_functionality
{
    internal static class Patch_OutcomeBlock
    {
        [HarmonyPatch(typeof(OutcomeBlock), nameof(XMLFromTree))]
        private static class XMLFromTree
        {
            private static void Postfix(EventNode tree, List<EventOutcome> __result)
            {
                if (__result == null || __result.Count == 0) return;
                Apply(tree, __result[0]);
            }

            private static void Apply(EventNode tree, EventOutcome outcome)
            {
                if (outcome == null) return;

                var effects = tree.Effects();
                if (effects == null) return;

                var diseaseEffect = outcome.diseaseEffect ?? new() { parameterEffects = [] };

                bool anyApply = false;
                foreach (var effect in effects.Children)
                {
                    if (effect.Type == ExtraFunctionality.EVOLVE_RANDOM_TECH_ID)
                    {
                        diseaseEffect.evolveRandomTech = true;
                        diseaseEffect.randomTech = Concat(diseaseEffect.randomTech, Util.StringToList(effect.Data));
                        anyApply = true;
                    }
                    else if (effect.Type == ExtraFunctionality.DEVOLVE_RANDOM_TECH_ID)
                    {
                        diseaseEffect.deEvolveRandomTech = true;
                        anyApply = true;
                    }
                    else if (effect.Type == ExtraFunctionality.HIDE_TECH_ID)
                    {
                        diseaseEffect.eventLockTech = Concat(diseaseEffect.eventLockTech,
                            [.. Util.StringToList(effect.Data).Select(ExtraFunctionality.AsEventLock)]);
                        anyApply = true;
                    }
                    else if (effect.Type == ExtraFunctionality.LOCK_TECH_ID)
                    {
                        diseaseEffect = ConcatWith(diseaseEffect, ExtraFunctionality.padlock,
                            [.. Util.StringToList(effect.Data).Select(ExtraFunctionality.AsEventLock)]);
                        anyApply = true;
                    }
                    else if (effect.Type == ExtraFunctionality.EVOLVE_TECH_ID)
                    {
                        diseaseEffect = diseaseEffect.With(ExtraFunctionality.evolve, effect.Data);
                        anyApply = true;
                    }
                    else if (effect.Type == ExtraFunctionality.AA_MAKE_AVAILABLE_ID)
                    {
                        diseaseEffect = diseaseEffect.With(ExtraFunctionality.aaMakeAvailable, effect.Data);
                        anyApply = true;
                    }
                }

                if (!anyApply) return;

                outcome.diseaseEffect = diseaseEffect;

                if (outcome.localEffect != null && outcome.localEffect.parameterEffects != null)
                {
                    outcome.localEffect.parameterEffects = [.. outcome.localEffect.parameterEffects
                            .Where(effect => effect.fieldName != null)];

                    if (outcome.localEffect.parameterEffects.Length == 0)
                    {
                        outcome.localEffect = null;
                    }
                }
            }

            private static T[] Concat<T>(T[] data, T[] extra)
            {
                return [.. (data ?? []).Concat(extra)];
            }

            private static DiseaseEffect ConcatWith<F>(DiseaseEffect instance, IAccess<DiseaseEffect, F[]> accessor, F[] extra)
            {
                return instance.With(accessor, Concat(instance.Get(accessor), extra));
            }
        }
    }
}
