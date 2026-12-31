using Mono.Cecil;
using Mono.Cecil.Cil;
using MonoMod.Utils;
using System.Collections.Generic;
using System.Xml.Linq;

namespace SCPlus.patcher.util
{
    internal static class MethodUtil
    {
        public static MethodDefinition Add(TypeDefinition type, string name, MethodAttributes methodAttributes, TypeReference returnType)
        {
            MethodDefinition definition = new(name, methodAttributes, returnType);
            type.Methods.Add(definition);
            return definition;
        }

        public static MethodDefinition Setter(TypeDefinition type, string name, MethodAttributes methodAttributes, FieldDefinition backingField)
        {
            MethodDefinition method = Add(type, $"set_{name}", methodAttributes, Patcher.Module.TypeSystem.Void);

            method.IsSetter = true;
            method.SemanticsAttributes = MethodSemanticsAttributes.Setter;

            var setterArg = new ParameterDefinition(backingField.FieldType);
            method.Parameters.Add(setterArg);

            var il = method.Body.GetILProcessor();
            il.Emit(OpCodes.Ldarg_0);
            il.Emit(OpCodes.Ldarg, setterArg);
            il.Emit(OpCodes.Stfld, backingField);
            il.Emit(OpCodes.Ret);

            return method;
        }

        public static MethodDefinition Getter(TypeDefinition type, string name, MethodAttributes methodAttributes, FieldDefinition backingField)
        {
            MethodDefinition method = Add(type, $"get_{name}", methodAttributes, backingField.FieldType);

            method.IsGetter = true;
            method.SemanticsAttributes = MethodSemanticsAttributes.Getter;

            var il = method.Body.GetILProcessor();
            il.Emit(OpCodes.Ldarg_0);
            il.Emit(OpCodes.Ldfld, backingField);
            il.Emit(OpCodes.Ret);

            return method;
        }

        public static MethodDefinition WithCustomAttribute(this MethodDefinition method, CustomAttribute customAttribute)
        {
            method.CustomAttributes.Add(customAttribute);
            return method;
        }

        public static MethodDefinition WithCustomAttributes(this MethodDefinition method, IEnumerable<CustomAttribute> customAttributes)
        {
            method.CustomAttributes.AddRange(customAttributes);
            return method;
        }
    }
}
