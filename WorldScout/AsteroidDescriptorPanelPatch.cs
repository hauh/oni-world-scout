using HarmonyLib;
using ProcGen;


namespace WorldScout
{
    [HarmonyPatch(typeof(AsteroidDescriptorPanel))]
    internal static class AsteroidDescriptorPanelPatch
    {
        [HarmonyPatch("OnPrefabInit")]
        [HarmonyPostfix]
        private static void OnPrefabInit_Postfix(AsteroidDescriptorPanel __instance)
        {
            __instance.gameObject.AddComponent<TraitsWidget>();
        }

        [HarmonyPatch("SelectAsteroidInCluster")]
        [HarmonyPostfix]
        private static void SelectAsteroidInCluster_Postfix(
            ProcGen.World asteroid,
            AsteroidDescriptorPanel selectedAsteroidDetailsPanel)
        {
            selectedAsteroidDetailsPanel.GetComponent<TraitsWidget>().Build(asteroid);
        }

        [HarmonyPatch("SetSelectedCluster")]
        [HarmonyPostfix]
        private static void SetSelectedCluster_Postfix(AsteroidDescriptorPanel detailPanel)
        {
            detailPanel.GetComponent<TraitsWidget>().Clear();
        }

        [HarmonyPatch("SetParameterDescriptors")]
        [HarmonyPostfix]
        private static void SetParameterDescriptors_Postfix(AsteroidDescriptorPanel __instance)
        {
            ClusterLayout layout = CustomGameSettings.Instance.GetCurrentClusterLayout();
            __instance.GetComponent<TraitsWidget>().Build(SettingsCache.worlds.GetWorldData(layout.GetStartWorld()));
        }
    }
}
