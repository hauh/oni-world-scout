using System.Collections.Generic;
using ProcGen;


namespace WorldScout
{
    internal static class TraitsSelectionStore
    {
        private static readonly Dictionary<ProcGen.World, HashSet<WorldTrait>> selections = [];

        internal static event System.Action Changed;

        internal static IEnumerable<(ProcGen.World Asteroid, HashSet<WorldTrait> Traits)> Selections
        {
            get
            {
                foreach (KeyValuePair<ProcGen.World, HashSet<WorldTrait>> pair in selections)
                    yield return (pair.Key, pair.Value);
            }
        }

        internal static bool HasSelectedTraits => selections.Count > 0;

        internal static bool IsSelected(ProcGen.World asteroid, WorldTrait trait)
        {
            return selections.TryGetValue(asteroid, out HashSet<WorldTrait> traits) && traits.Contains(trait);
        }

        internal static bool Add(ProcGen.World asteroid, WorldTrait trait)
        {
            if (!IsMaxSelected(asteroid, out _) && !HasConflict(asteroid, trait, out _))
                if (GetOrCreate(asteroid).Add(trait))
                {
                    Changed?.Invoke();
                    return true;
                }
            return false;
        }

        internal static bool IsMaxSelected(ProcGen.World asteroid, out int max)
        {
            max = TraitsCatalog.GetMaxSelectableTraits(asteroid);
            return selections.TryGetValue(asteroid, out HashSet<WorldTrait> traits) && traits.Count >= max;
        }

        internal static bool HasConflict(ProcGen.World asteroid, WorldTrait trait, out WorldTrait conflict)
        {
            if (selections.TryGetValue(asteroid, out HashSet<WorldTrait> traits))
                foreach (WorldTrait selected in traits)
                    if (TraitsCatalog.Conflicts(selected, trait))
                    {
                        conflict = selected;
                        return true;
                    }
            conflict = null;
            return false;
        }

        internal static bool Remove(ProcGen.World asteroid, WorldTrait trait)
        {
            if (selections.TryGetValue(asteroid, out HashSet<WorldTrait> traits) && traits.Remove(trait))
            {
                if (traits.Count == 0)
                    selections.Remove(asteroid);
                Changed?.Invoke();
                return true;
            }
            return false;
        }

        internal static void Clear()
        {
            if (selections.Count == 0)
                return;

            selections.Clear();
            Changed?.Invoke();
        }

        private static HashSet<WorldTrait> GetOrCreate(ProcGen.World asteroid)
        {
            if (selections.TryGetValue(asteroid, out HashSet<WorldTrait> traits))
                return traits;

            traits = [];
            selections[asteroid] = traits;
            return traits;
        }
    }
}
