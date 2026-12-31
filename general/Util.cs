using HarmonyLib;
using SCPlus.plugin.func.lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace SCPlus.general
{
    internal static class Util
    {
        internal static string[] StringToList(string data)
        {
            if (string.IsNullOrEmpty(data)) { return null; }
            return [.. data.Split(',').Select(element => element.Trim())];
        }

        internal static string ListToString(IEnumerable<string> data)
        {
            if (data == null) { return ""; }
            return data.Join(delimiter: ",");
        }

        internal static void SetTech(this UIDropdownPopupList dropdown, bool includeNone = false, Func<Technology, bool> validator = null)
        {
            var validTech = validator != null ? Technologies.Where(validator) : Technologies;

            dropdown.Clear();
            dropdown.contents.Clear();

            if (includeNone)
            {
                dropdown.AddElement(CLocalisationManager.GetText("UI_None"));
            }

            foreach (var tech in validTech)
            {
                dropdown.AddElement(CLocalisationManager.GetText(tech.name, ignoreErrors: true), value: tech.id);
            }
        }

        internal static void SetAA(this UIDropdownPopupList dropdown, string noneValue = null, Func<SCPlus_AbilityTypeDummy, bool> validator = null)
        {
            var abilities = validator != null ? Abilities.Where(validator) : Abilities;

            dropdown.Clear();
            dropdown.contents.Clear();

            if (noneValue != null)
            {
                dropdown.AddElement(CLocalisationManager.GetText("UI_None"), value: noneValue);
            }

            foreach (var ability in abilities)
            {
                dropdown.AddElement(CLocalisationManager.GetText($"SCPlus_UI_AA_{ability}", ignoreErrors: true), value: ability.ToString());
            }
        }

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

        private static Disease CurrentDisease => ScenarioCreatorAPI.Instance.CurrentDisease;
        private static IEnumerable<Technology> Technologies =>
            CurrentDisease != null ? CurrentDisease.technologies : ScenarioCreatorAPI.Instance.allTechs.Values;
        private static IEnumerable<SCPlus_AbilityTypeDummy> Abilities => GetValues<SCPlus_AbilityTypeDummy>();
    }
}
