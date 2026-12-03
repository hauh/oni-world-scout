using System.Collections.Generic;
using System.Reflection;
using ProcGen;
using UnityEngine;
using UnityEngine.UI;


namespace WorldScout
{
    internal class TraitsWidget : KMonoBehaviour
    {
        private static readonly FieldInfo PrefabTraitWidgetField = typeof(AsteroidDescriptorPanel)
            .GetField("prefabTraitWidget", BindingFlags.Instance | BindingFlags.NonPublic);

        private GameObject section;

        internal void Build(ProcGen.World asteroid)
        {
            Clear();

            List<WorldTrait> traits = TraitsCatalog.GetPossibleTraits(asteroid);
            if (traits.Count == 0)
                return;

            AsteroidDescriptorPanel panel = GetComponent<AsteroidDescriptorPanel>();

            CreateSection();
            CreateHeader(panel);
            CreateContents(panel, asteroid, traits);

            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)section.transform);
        }

        internal void Clear()
        {
            Destroy(section);
            section = null;
        }

        private void CreateSection()
        {
            section = new("WorldScout_PossibleTraitsSection", typeof(RectTransform));
            section.transform.SetParent(transform, false);

            VerticalLayoutGroup layout = section.AddComponent<VerticalLayoutGroup>();
            layout.childForceExpandHeight = false;
            layout.padding = new RectOffset(0, 0, 8, 8);
            layout.spacing = 8f;
        }

        private void CreateHeader(AsteroidDescriptorPanel panel)
        {
            GameObject header = Util.KInstantiateUI(panel.headerLabel.gameObject, section, force_active: true);
            header.name = "Header";

            LocText label = header.GetComponent<LocText>();
            label.key = "";
            label.SetText(STRINGS.WORLDSCOUT.POSSIBLE_TRAITS);
            label.fontSize = 14f;
        }

        private void CreateContents(AsteroidDescriptorPanel panel, ProcGen.World asteroid, List<WorldTrait> traits)
        {
            GameObject contents = new("Contents", typeof(RectTransform));
            contents.transform.SetParent(section.transform, false);

            GameObject prefabTraitWidget = (GameObject)PrefabTraitWidgetField.GetValue(panel);
            GridLayoutGroup layout = contents.AddComponent<GridLayoutGroup>();
            layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            layout.constraintCount = 2;
            layout.spacing = new Vector2(6f, 6f);
            layout.cellSize = new Vector2(
                (((RectTransform)transform).rect.width - layout.spacing.x) / 2f,
                ((RectTransform)prefabTraitWidget.transform).sizeDelta.y);

            foreach (WorldTrait trait in traits)
                TraitSelector.Create(prefabTraitWidget, contents, trait, asteroid);
        }
    }
}
