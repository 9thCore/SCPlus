using Mono.Cecil;
using System.Collections.Generic;
using System.Linq;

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

            foreach (var field in FieldPatches)
            {
                Patcher.Log(field.Apply(type));
            }
        }

        protected abstract string TypeName { get; }
        protected abstract IEnumerable<FieldPatchDefinition> FieldPatches { get; }

        protected abstract record FieldPatchDefinition { public abstract AttemptStatus Apply(TypeDefinition type); }

        protected record FieldExistencePatchDefinition(string Name, FieldAttributes Attributes, TypeDefinition Type) : FieldPatchDefinition
        {
            public override AttemptStatus Apply(TypeDefinition type)
            {
                if (type.Fields.Any(field => field.Name == Name))
                {
                    return AttemptStatus.Info($"(Field) {type.Name}.{Name} already exists, skipping...");
                }

                type.Fields.Add(new FieldDefinition(Name, Attributes, Type));
                return AttemptStatus.Success;
            }
        }
    }
}
