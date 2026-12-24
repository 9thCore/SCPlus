using System.Collections.Generic;
using Mono.Cecil;

namespace SCPlus.patcher.impl
{
    internal class TechnologyPatchDefinition : TypePatchDefinition
    {
        protected override string TypeName => nameof(Technology);

        protected override IEnumerable<FieldPatchDefinition> FieldPatches => [
            new FieldExistencePatchDefinition("padlocked", FieldAttributes.Public, Module.TypeSystem.Boolean.Resolve())
            ];
    }
}
