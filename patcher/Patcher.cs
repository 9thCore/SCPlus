using Mono.Cecil;
using SCPlus.patcher.impl;
using System;
using System.Collections.Generic;

namespace SCPlus
{
    public class Patcher
    {
        public static IEnumerable<string> TargetDLLs => ["Assembly-CSharp.dll"];

        public static void Patch(AssemblyDefinition assembly)
        {
            ModuleDefinition module = assembly.MainModule;
            Module = module;

            new TechnologyPatchDefinition().Apply(module);
            new DiseaseEffectPatchDefinition().Apply(module);
        }

        public static void Finish()
        {
            Log("Successfully patched.");
        }

        internal static void Log(object message)
        {
            Console.WriteLine($"{PREFIX} {message}");
        }

        internal static void LogError(object message)
        {
            Console.Error.WriteLine($"{PREFIX} {message}");
        }

        internal static void Log(AttemptStatus status)
        {
            if (status.IsSuccess) { return; }
            if (status.IsInfo) { Log(status.Message); return; }
            if (status.IsError) { LogError(status.Message); return; }
        }

        internal static ModuleDefinition Module;
        private const string PREFIX = "[SCPlus: patcher module]";
    }
}
