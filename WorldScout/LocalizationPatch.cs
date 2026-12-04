using System;
using System.IO;
using System.Reflection;
using System.Text;
using HarmonyLib;
using UnityEngine;


namespace WorldScout
{
    [HarmonyPatch(typeof(Localization))]
    internal static class LocalizationPatch
    {
        [HarmonyPatch(nameof(Localization.Initialize))]
        [HarmonyPostfix]
        private static void Initialize_Postfix()
        {
            try
            {
                string code = Localization.GetCurrentLanguageCode();
                if (string.IsNullOrEmpty(code))
                    return;

                string language = code.Split('_')[0].ToLowerInvariant();
                string modDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                string file = Path.Combine(modDirectory, "translations", language + ".po");
                if (!File.Exists(file))
                    return;

                Localization.LoadTranslation(File.ReadAllLines(file, Encoding.UTF8));
                LocString.CreateLocStringKeys(typeof(STRINGS.WORLDSCOUT));
            }
            catch (Exception e)
            {
                Debug.LogError("[World Scout] failed to load translations:\n" + e);
            }
        }
    }
}
