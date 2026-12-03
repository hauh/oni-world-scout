using System;
using System.Collections.Generic;
using System.Diagnostics;
using Klei.CustomSettings;
using ProcGen;
using ProcGenGame;


namespace WorldScout
{
    internal static class SeedFinder
    {
        private const long MaxSearchMilliseconds = 1500;

        internal static void Search(ColonyDestinationSelectScreen screen)
        {
            List<(ProcGen.World Asteroid, HashSet<WorldTrait> Traits)> requirements = [.. TraitsSelectionStore.Selections];
            Func<int, ProcGen.World, int> positionOf = CreatePositionLookup(CustomGameSettings.Instance.GetCurrentClusterLayout());

            KRandom random = new();
            Stopwatch stopwatch = Stopwatch.StartNew();
            int attempts = 0;

            while (stopwatch.ElapsedMilliseconds < MaxSearchMilliseconds)
            {
                attempts++;
                int seed = random.Next(1, int.MaxValue);
                if (!Matches(seed, requirements, positionOf))
                    continue;

                CustomGameSettings.Instance.SetQualitySetting(CustomGameSettingConfigs.WorldgenSeed, seed.ToString());
                return;
            }

            ShowNotFoundPopup(screen, attempts);
        }

        private static Func<int, ProcGen.World, int> CreatePositionLookup(ClusterLayout clusterLayout)
        {
            if (CustomGameSettings.Instance.GetActiveWorldMixingSettings().Count == 0)
                return (_, world) => clusterLayout.worldPlacements.FindIndex(p => p.world == world.filePath);

            MutatedClusterLayout mixing = new(clusterLayout);
            int mixedSeed = 0;
            return (seed, world) =>
            {
                if (seed != mixedSeed)
                {
                    if (!WorldgenMixing.RefreshWorldMixing(mixing, seed, isRunningWorldgenDebug: true, muteErrors: true))
                        return -1;
                    mixedSeed = seed;
                }
                return mixing.layout.worldPlacements.FindIndex(p => p.world == world.filePath);
            };
        }

        private static bool Matches(
            int seed,
            List<(ProcGen.World Asteroid, HashSet<WorldTrait> Traits)> requirements,
            Func<int, ProcGen.World, int> positionOf)
        {
            foreach ((ProcGen.World asteroid, HashSet<WorldTrait> traits) in requirements)
            {
                int position = positionOf(seed, asteroid);
                if (position < 0)
                    return false;

                List<string> rolled = SettingsCache.GetRandomTraits(seed + position, asteroid);
                foreach (WorldTrait trait in traits)
                    if (!rolled.Contains(trait.filePath))
                        return false;
            }
            return true;
        }

        private static void ShowNotFoundPopup(ColonyDestinationSelectScreen screen, int attempts)
        {
            ConfirmDialogScreen dialog = Util.KInstantiateUI<ConfirmDialogScreen>(
                ScreenPrefabs.Instance.ConfirmDialogScreen.gameObject,
                screen.gameObject,
                force_active: true);
            dialog.PopupConfirmDialog(
                string.Format(STRINGS.WORLDSCOUT.NO_MATCH_TEXT.text, attempts),
                null,
                null,
                null,
                null,
                STRINGS.WORLDSCOUT.NO_MATCH_TITLE.text);
        }
    }
}
