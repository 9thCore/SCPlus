using Mono.Cecil;
using SCPlus.patcher.util;
using System.Collections.Generic;
using System.Linq;

namespace SCPlus.patcher.definition.member
{
    internal abstract record FieldPatchDefinition : IMemberPatchDefinition
    {
        public abstract AttemptStatus Apply(TypeDefinition type);

        public record Simple(string Name, FieldAttributes Attributes, TypeReference FieldType) : FieldPatchDefinition
        {
            private readonly List<CustomAttribute> attributes = [];

            public override AttemptStatus Apply(TypeDefinition type)
            {
                if (type.Fields.Any(field => field.Name == Name))
                {
                    return AttemptStatus.Info($"(Field) {type.Name}.{Name} already exists, skipping...");
                }

                FieldUtil.Add(type, Name, Attributes, FieldType).WithCustomAttributes(attributes);
                return AttemptStatus.Success;
            }

            public Simple WithXMLElementAttribute(string name)
            {
                attributes.Add(Util.XMLElement(name));
                return this;
            }
        }
    }
}
