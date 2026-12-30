using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace SCPlus.plugin.patch
{
    internal abstract class BasePatchHandler
    {
        public virtual void Patch(Harmony harmony)
        {
            if (!CanApply) return;

            Plugin.LogDebug($"Applying patches: {GetType().Namespace}");

            foreach (var patch in Patches)
            {
                foreach (var nestedType in patch.GetNestedTypes(BindingFlags.NonPublic | BindingFlags.Static))
                {
                    Plugin.LogDebug($"- supplier: {nestedType}");

                    harmony.PatchAll(nestedType);
                }
            }
        }

        protected abstract bool CanApply { get; }
        protected abstract IEnumerable<Type> Patches { get; }
    }

    internal abstract class BasePatchHandler<T> : BasePatchHandler where T : BasePatchHandler, new()
    {
        public static T Instance
        {
            get
            {
                instance ??= new();
                return instance;
            }
        }

        private static T instance;
    }
}
