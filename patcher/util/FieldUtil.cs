using Mono.Cecil;
using MonoMod.Utils;
using System.Collections.Generic;

namespace SCPlus.patcher.util
{
    internal static class FieldUtil
    {
        public static FieldDefinition Add(TypeDefinition type, string name, FieldAttributes fieldAttributes, TypeReference fieldType)
        {
            FieldDefinition definition = new(name, fieldAttributes, fieldType);
            type.Fields.Add(definition);
            return definition;
        }

        public static FieldDefinition BackingField(TypeDefinition type, string name, FieldAttributes fieldAttributes, TypeReference fieldType)
            => Add(type, $"<{name}>k__BackingField", fieldAttributes, fieldType);

        public static FieldDefinition WithCustomAttribute(this FieldDefinition field, CustomAttribute customAttribute)
        {
            field.CustomAttributes.Add(customAttribute);
            return field;
        }

        public static FieldDefinition WithCustomAttributes(this FieldDefinition field, IEnumerable<CustomAttribute> customAttributes)
        {
            field.CustomAttributes.AddRange(customAttributes);
            return field;
        }
    }
}
