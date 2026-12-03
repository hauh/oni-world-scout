using HarmonyLib;
using Klei.CustomSettings;


namespace WorldScout
{
    [HarmonyPatch(typeof(ColonyDestinationSelectScreen))]
    internal static class ColonyDestinationSelectScreenPatch
    {
        [HarmonyPatch("OnPrefabInit")]
        [HarmonyPostfix]
        private static void OnPrefabInit_Postfix(ColonyDestinationSelectScreen __instance)
        {
            __instance.gameObject.AddComponent<SelectedTraitsIndicator>();
        }

        [HarmonyPatch("OnSpawn")]
        [HarmonyPostfix]
        private static void OnSpawn_Postfix()
        {
            CustomGameSettings settings = CustomGameSettings.Instance;
            settings.OnQualitySettingChanged -= OnQualitySettingChanged;
            settings.OnQualitySettingChanged += OnQualitySettingChanged;
        }

        [HarmonyPatch("RefreshRowsAndDescriptions")]
        [HarmonyPostfix]
        private static void RefreshRowsAndDescriptions_Postfix(ColonyDestinationSelectScreen __instance)
        {
            if (TraitsSelectionStore.HasSelectedTraits)
                __instance.GetComponent<SelectedTraitsIndicator>().Refresh();
        }

        [HarmonyPatch("ShuffleClicked")]
        [HarmonyPrefix]
        private static bool ShuffleClicked_Prefix(ColonyDestinationSelectScreen __instance)
        {
            if (!TraitsSelectionStore.HasSelectedTraits)
                return true;

            SeedFinder.Search(__instance);
            return false;
        }

        [HarmonyPatch("OnCleanUp")]
        [HarmonyPostfix]
        private static void OnCleanUp_Postfix()
        {
            CustomGameSettings.Instance.OnQualitySettingChanged -= OnQualitySettingChanged;
            TraitsSelectionStore.Clear();
        }

        private static void OnQualitySettingChanged(SettingConfig config, SettingLevel level)
        {
            if (config == CustomGameSettingConfigs.ClusterLayout)
                TraitsSelectionStore.Clear();
        }
    }
}
