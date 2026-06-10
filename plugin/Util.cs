using SCPlus.patch.lang;
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace SCPlus.plugin
{
    internal static class Util
    {
        internal static TEnum[] GetValues<TEnum>() where TEnum : Enum
        {
            return [.. typeof(TEnum)
                    .GetFields(BindingFlags.Static | BindingFlags.Public)
                    .Select(fieldInfo => (TEnum)fieldInfo.GetValue(null))];
        }
        
        internal static bool HasFlag(this Enum value, Enum flag)
        {
            return (Convert.ToInt64(value) & Convert.ToInt64(flag)) != 0;
        }

        internal static void AddElementsSafe(this UIDropdownPopupList dropdown, params DropdownListElement[] elements)
        {
            IEnumerator Coroutine()
            {
                // For some reason, doing this earlier causes vanilla elements to be dropped?
                yield return new WaitUntil(() => dropdown.elements.Count > 0);

                foreach (var element in elements)
                {
                    dropdown.AddElement(element.FullName, value: element.Value);
                }
            }

            StartCoroutine(Coroutine());
        }

        internal static void StartCoroutine(IEnumerator coroutine)
        {
            Instance.StartCoroutine(coroutine);
        }

        internal record struct DropdownListElement(string Name, string Value = null, bool ModTranslated = false)
        {
            public readonly string FullName => ModTranslated ? $"{LanguageRegister.SCPLUS_TRANSLATION_KEY}_{Name}" : Name;
        }

        private static CoroutineHelper Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new GameObject("SCPLUS_CoroutineHelper").AddComponent<CoroutineHelper>();
                }

                return instance;
            }
        }
        private static CoroutineHelper instance;
        private class CoroutineHelper : MonoBehaviour
        {

        }
    }
}
