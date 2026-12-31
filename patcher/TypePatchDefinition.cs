using Mono.Cecil;
using SCPlus.patcher.definition.member;
using System.Collections.Generic;

namespace SCPlus.patcher
{
    internal abstract class TypePatchDefinition : PatchDefinition
    {
        public override void Apply(ModuleDefinition module)
        {
            TypeDefinition type = module.GetType(TypeName);

            if (type == null)
            {
                Patcher.LogError($"Could not find type {TypeName}, cannot apply {GetType().FullName}");
                return;
            }

            foreach (var patch in MemberPatches)
            {
                Patcher.Log(patch.Apply(type));
            }
        }

        protected abstract string TypeName { get; }
        protected abstract IEnumerable<IMemberPatchDefinition> MemberPatches { get; }
    }
}
