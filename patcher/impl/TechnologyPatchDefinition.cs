using System.Collections.Generic;
using Mono.Cecil;
using SCPlus.patcher.definition.member;

namespace SCPlus.patcher.impl
{
    internal class TechnologyPatchDefinition : TypePatchDefinition
    {
        protected override string TypeName => nameof(Technology);

        protected override IEnumerable<IMemberPatchDefinition> MemberPatches => [
            new FieldPatchDefinition.Simple("padlocked", FieldAttributes.Public, Module.TypeSystem.Boolean)
            ];
    }
}
