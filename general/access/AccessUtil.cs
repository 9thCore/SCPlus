namespace SCPlus.general.access
{
    internal static class AccessUtil
    {
        internal static T With<T, U>(this T instance, IAccess<T, U> access, U value)
        {
            instance.Set(access, value);
            return instance;
        }

        internal static void Set<T, U>(this T instance, IAccess<T, U> access, U value) => access.Set(instance, value);
        internal static U Get<T, U>(this T instance, IAccess<T, U> access) => access.Get(instance);
    }
}
