using System.Reflection;

namespace SCPlus.general.access
{
    internal interface IAccess<T>
    {
        public static IAccess<T> For(FieldInfo field) => new FieldAccess(field);

        public T Get(object instance);
        public void Set(object instance, T value);

        private record FieldAccess(FieldInfo Field) : IAccess<T>
        {
            T IAccess<T>.Get(object instance) => (T) Field.GetValue(instance);
            void IAccess<T>.Set(object instance, T value) => Field.SetValue(instance, value);
        }
    }
}
