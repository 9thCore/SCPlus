using Mono.Cecil;
using Mono.Cecil.Rocks;
using SCPlus.patcher.definition.member;
using System.Collections.Generic;

namespace SCPlus.patcher.impl
{
    internal class DiseaseEffectPatchDefinition : TypePatchDefinition
    {
        protected override string TypeName => nameof(DiseaseEffect);

        protected override IEnumerable<IMemberPatchDefinition> MemberPatches => [
            new PropertyPatchDefinition.Identity("padlockTech", Module.GetType(nameof(EventLockTech)).MakeArrayType())
            .WithXMLElementAttribute("PadlockTech"),
            new PropertyPatchDefinition.Identity("evolveTech", Module.TypeSystem.String)
            .WithXMLElementAttribute("EvolveTech"),
            new PropertyPatchDefinition.Identity("aaMakeAvailable", Module.TypeSystem.String)
            .WithXMLElementAttribute("AAMakeAvailable")
            ];
    }
}
