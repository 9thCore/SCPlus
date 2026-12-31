using Mono.Cecil;

namespace SCPlus.patcher.definition.member
{
    internal interface IMemberPatchDefinition
    {
        public abstract AttemptStatus Apply(TypeDefinition type);
    }
}
