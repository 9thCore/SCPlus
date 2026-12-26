using Mono.Cecil;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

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

        protected record FieldExistencePatchDefinition(string Name, FieldAttributes Attributes, TypeReference Type) : FieldPatchDefinition
        {
            private readonly List<CustomAttribute> attributes = [];

            public override AttemptStatus Apply(TypeDefinition type)
            {
                if (type.Fields.Any(field => field.Name == Name))
                {
                    return AttemptStatus.Info($"(Field) {type.Name}.{Name} already exists, skipping...");
                }

                FieldDefinition definition = new(Name, Attributes, Type);
                
                foreach (var attr in attributes)
                {
                    definition.CustomAttributes.Add(attr);
                }

                type.Fields.Add(definition);
                return AttemptStatus.Success;
            }

            public FieldExistencePatchDefinition WithXMLElementAttribute(string name)
            {
                attributes.Add(XMLElement(name));
                return this;
            }

            private static readonly MethodReference xmlElementCtor = Module.ImportReference(typeof(XmlElementAttribute).GetConstructor([typeof(string)]));
            private static CustomAttribute XMLElement(string name)
            {
                Patcher.LogError(xmlElementCtor);
                var attribute = new CustomAttribute(xmlElementCtor);
                attribute.ConstructorArguments.Add(new(Module.TypeSystem.String, name));
                return attribute;
            }
        }
    }
}
