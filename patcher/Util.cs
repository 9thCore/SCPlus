using Mono.Cecil;
using System.Xml.Serialization;

namespace SCPlus.patcher
{
    internal static class Util
    {
        public static CustomAttribute XMLElement(string name)
        {
            var attribute = new CustomAttribute(xmlElementCtor);
            attribute.ConstructorArguments.Add(new(Module.TypeSystem.String, name));
            return attribute;
        }

        private static readonly MethodReference xmlElementCtor = Module.ImportReference(typeof(XmlElementAttribute).GetConstructor([typeof(string)]));
        private static ModuleDefinition Module => Patcher.Module;
    }
}
