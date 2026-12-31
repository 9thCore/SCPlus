using Mono.Cecil;
using SCPlus.patcher.util;
using System.Collections.Generic;
using System.Linq;

namespace SCPlus.patcher.definition.member
{
    internal abstract record PropertyPatchDefinition : IMemberPatchDefinition
    {
        public abstract AttemptStatus Apply(TypeDefinition type);

        public record Identity(string Name, TypeReference Type) : PropertyPatchDefinition
        {
            private readonly List<CustomAttribute> attributes = [];

            public override AttemptStatus Apply(TypeDefinition type)
            {
                if (type.Properties.Any(property => property.Name == Name))
                {
                    return AttemptStatus.Info($"(Property) {type.Name}.{Name} already exists, skipping...");
                }

                var backingField = FieldUtil.BackingField(type, Name, FieldAttributes.Private, Type);

                PropertyDefinition definition = new(Name, PropertyAttributes.None, Type)
                {
                    SetMethod = MethodUtil.Setter(type, Name, MethodAttributes.Public, backingField),
                    GetMethod = MethodUtil.Getter(type, Name, MethodAttributes.Public, backingField)
                };

                foreach (var attr in attributes)
                {
                    definition.CustomAttributes.Add(attr);
                }

                type.Properties.Add(definition);
                return AttemptStatus.Success;
            }

            public Identity WithXMLElementAttribute(string name)
            {
                attributes.Add(Util.XMLElement(name));
                return this;
            }
        }
    }
}
