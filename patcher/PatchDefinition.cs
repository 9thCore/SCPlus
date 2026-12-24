using Mono.Cecil;

namespace SCPlus.patcher
{
    internal abstract class PatchDefinition
    {
        public abstract void Apply(ModuleDefinition module);

        protected static ModuleDefinition Module => Patcher.Module;
    }
}
