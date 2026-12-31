using System.Collections.Generic;
using Mono.Cecil;
using SCPlus.patcher.definition.member;

namespace SCPlus.patcher.impl
{
    internal class TechnologyPatchDefinition : TypePatchDefinition
    {
        protected override string TypeName => nameof(Technology);

        protected override IEnumerable<IMemberPatchDefinition> MemberPatches => [
            new FieldPatchDefinition.Simple("padlocked", FieldAttributes.Public, Module.TypeSystem.Boolean),
            new FieldPatchDefinition.Simple("padlockId", FieldAttributes.Public, Module.TypeSystem.String),
            new FieldPatchDefinition.Simple("applyPadlockId", FieldAttributes.Public, Module.TypeSystem.String),
            new FieldPatchDefinition.Simple("devolveId", FieldAttributes.Public, Module.TypeSystem.String),
            new FieldPatchDefinition.Simple("applyDevolveIds", FieldAttributes.Public, Module.TypeSystem.String),
            new FieldPatchDefinition.Simple("skipIncreaseTypeCost", FieldAttributes.Public, Module.TypeSystem.Boolean)
            ];
    }
}
