using Mono.Cecil;
using Mono.Cecil.Rocks;
using System.Collections.Generic;

namespace SCPlus.patcher.impl
{
    internal class DiseaseEffectPatchDefinition : TypePatchDefinition
    {
        protected override string TypeName => nameof(DiseaseEffect);

        protected override IEnumerable<FieldPatchDefinition> FieldPatches => [
            new FieldExistencePatchDefinition("padlockTech", FieldAttributes.Public, Module.GetType(nameof(EventLockTech)).MakeArrayType())
            .WithXMLElementAttribute("PadlockTech"),
            new FieldExistencePatchDefinition("evolveTech", FieldAttributes.Public, Module.TypeSystem.String)
            .WithXMLElementAttribute("EvolveTech")
            ];
    }
}
