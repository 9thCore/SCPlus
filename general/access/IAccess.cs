using HarmonyLib;
using SCPlus.plugin;
using System;
using System.Linq.Expressions;
using System.Reflection;

namespace SCPlus.general.access
{
    internal interface IAccess<T, U>
    {
        public static IAccess<T, U> Property(string name) => new PropertyAccess(name);
        public static IAccess<T, U> Field(string name) => new FieldAccess(name);

        public U Get(T instance);
        public void Set(T instance, U value);

        private record PropertyAccess : IAccess<T, U>
        {
            public PropertyAccess(string name)
            {
                var member = AccessTools.Property(typeof(T), name);

                if (member == null)
                {
                    Plugin.LogError($"{nameof(PropertyAccess)}: Could not find {typeof(T).Name}.{name}, access may not work correctly");

                    GetValue = _ => default;
                    SetValue = (_, _) => { };
                    return;
                }

                var instanceParameter = Expression.Parameter(typeof(T), "instance");
                var valueParameter = Expression.Parameter(typeof(U), "value");

                GetValue = Expression.Lambda<Func<T, U>>(
                    Expression.Property(
                        instanceParameter,
                        member
                        ),
                    instanceParameter
                    ).Compile();

                SetValue = Expression.Lambda<Action<T, U>>(
                    Expression.Assign(
                        Expression.Property(
                            instanceParameter,
                            member
                            ),
                        valueParameter
                        ),
                    instanceParameter,
                    valueParameter
                    ).Compile();
            }

            U IAccess<T, U>.Get(T instance) => GetValue(instance);
            void IAccess<T, U>.Set(T instance, U value) => SetValue(instance, value);

            private readonly Func<T, U> GetValue;
            private readonly Action<T, U> SetValue;
        }

        private record FieldAccess : IAccess<T, U>
        {
            public FieldAccess(string name)
            {
                var member = AccessTools.Field(typeof(T), name);

                if (member == null)
                {
                    Plugin.LogError($"{nameof(FieldAccess)}: Could not find {typeof(T).Name}.{name}, access may not work correctly");

                    GetValue = _ => default;
                    SetValue = (_, _) => { };
                    return;
                }

                var instanceParameter = Expression.Parameter(typeof(T), "instance");
                var valueParameter = Expression.Parameter(typeof(U), "value");

                GetValue = Expression.Lambda<Func<T, U>>(
                    Expression.Field(
                        instanceParameter,
                        member
                        ),
                    instanceParameter
                    ).Compile();

                SetValue = Expression.Lambda<Action<T, U>>(
                    Expression.Assign(
                        Expression.Field(
                            instanceParameter,
                            member
                            ),
                        valueParameter
                        ),
                    instanceParameter,
                    valueParameter
                    ).Compile();
            }

            U IAccess<T, U>.Get(T instance) => GetValue(instance);
            void IAccess<T, U>.Set(T instance, U value) => SetValue(instance, value);

            private readonly Func<T, U> GetValue;
            private readonly Action<T, U> SetValue;
        }
    }
}
