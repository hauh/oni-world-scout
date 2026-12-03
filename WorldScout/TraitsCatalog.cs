using System.Collections.Generic;
using ProcGen;


namespace WorldScout
{
    internal static class TraitsCatalog
    {
        internal static List<WorldTrait> GetPossibleTraits(ProcGen.World asteroid)
        {
            List<WorldTrait> possible = [];
            if (!asteroid.disableWorldTraits
                && asteroid.worldTraitRules != null
                && CustomGameSettings.Instance.GetCurrentClusterLayout().fixedCoordinate == -1)
            {
                foreach (WorldTrait trait in SettingsCache.GetCachedWorldTraits())
                    if (AnyRuleAllows(asteroid, trait))
                        possible.Add(trait);
            }
            return possible;
        }

        private static bool AnyRuleAllows(ProcGen.World asteroid, WorldTrait trait)
        {
            foreach (ProcGen.World.TraitRule rule in asteroid.worldTraitRules)
            {
                if (rule.specificTraits != null && rule.specificTraits.Contains(trait.filePath))
                    return true;

                if (rule.max > 0
                    && (rule.requiredTags == null || rule.requiredTags.TrueForAll(tag => trait.traitTagsSet.Contains(tag)))
                    && (rule.forbiddenTags == null || !rule.forbiddenTags.Exists(tag => trait.traitTagsSet.Contains(tag)))
                    && (rule.forbiddenTraits == null || !rule.forbiddenTraits.Contains(trait.filePath)))
                    return trait.IsValid(asteroid, logErrors: false);
            }
            return false;
        }

        internal static bool Conflicts(WorldTrait first, WorldTrait second)
        {
            return first.exclusiveWith.Contains(second.filePath)
                || second.exclusiveWith.Contains(first.filePath)
                || first.exclusiveWithTags.Exists(second.exclusiveWithTags.Contains);
        }

        internal static int GetMaxSelectableTraits(ProcGen.World asteroid)
        {
            int max = 0;
            if (asteroid.worldTraitRules != null)
                foreach (ProcGen.World.TraitRule rule in asteroid.worldTraitRules)
                    max += rule.max;
            return max;
        }

        internal static bool IsGuaranteed(ProcGen.World asteroid, WorldTrait trait)
        {
            if (asteroid.worldTraitRules != null)
                foreach (ProcGen.World.TraitRule rule in asteroid.worldTraitRules)
                    if (rule.specificTraits != null && rule.specificTraits.Contains(trait.filePath))
                        return true;
            return false;
        }
    }
}
