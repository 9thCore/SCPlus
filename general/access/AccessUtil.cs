namespace SCPlus.general.access
{
    internal static class AccessUtil
    {
        internal static T With<T, F>(this T instance, IAccess<F> access, F value)
        {
            instance.Set(access, value);
            return instance;
        }

        internal static void Set<T, F>(this T instance, IAccess<F> access, F value) => access.Set(instance, value);
        internal static F Get<T, F>(this T instance, IAccess<F> access) => access.Get(instance);
    }
}
