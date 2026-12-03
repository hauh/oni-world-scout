using System.Collections.Generic;
using System.Reflection;
using ProcGen;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


namespace WorldScout
{
    internal class SelectedTraitsIndicator : KMonoBehaviour
    {
        private static readonly FieldInfo ShuffleButtonField = typeof(ColonyDestinationSelectScreen)
            .GetField("shuffleButton", BindingFlags.Instance | BindingFlags.NonPublic);

        private GameObject badge;
        private LocText label;
        private ToolTip tooltip;

        protected override void OnPrefabInit()
        {
            base.OnPrefabInit();

            ColonyDestinationSelectScreen screen = GetComponent<ColonyDestinationSelectScreen>();
            KButton shuffleButton = (KButton)ShuffleButtonField.GetValue(screen);

            CreateBadge(shuffleButton);
            CreateLabel();
            tooltip = shuffleButton.GetComponent<ToolTip>();
            TraitsSelectionStore.Changed += Refresh;
        }

        protected override void OnCleanUp()
        {
            TraitsSelectionStore.Changed -= Refresh;
            base.OnCleanUp();
        }

        internal void Refresh()
        {
            int total = 0;
            List<string> summaryLines = [];
            foreach ((ProcGen.World asteroid, HashSet<WorldTrait> traits) in TraitsSelectionStore.Selections)
            {
                List<string> names = [];
                foreach (WorldTrait trait in traits)
                    names.Add(Strings.Get(trait.name));
                summaryLines.Add(asteroid.GetProperName() + ": " + string.Join(", ", names));
                total += traits.Count;
            }

            badge.SetActive(total > 0);
            label.SetText(total.ToString());
            UpdateTooltip(summaryLines);
        }

        private void UpdateTooltip(List<string> summaryLines)
        {
            if (tooltip.multiStringCount == 0)
                return;

            tooltip.SetSimpleTooltip(tooltip.GetMultiString(0));
            if (summaryLines.Count > 0)
                tooltip.AddMultiStringTooltip("\n" + string.Join("\n", summaryLines), tooltip.GetStyleSetting(0));
        }

        private void CreateBadge(KButton parent)
        {
            badge = new GameObject("WorldScout_SelectedTraitsBadge", typeof(RectTransform));
            badge.transform.SetParent(parent.transform, false);
            badge.SetActive(false);
            badge.AddComponent<Outline>();

            RectTransform rect = (RectTransform)badge.transform;
            rect.anchorMin = Vector2.one;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = new Vector2(22f, 22f);

            Image fill = badge.AddComponent<Image>();
            fill.sprite = Assets.GetSprite("web_rounded");
            fill.type = Image.Type.Sliced;
            fill.color = SelectorColors.Selected;
            fill.raycastTarget = false;
        }

        private void CreateLabel()
        {
            GameObject labelObject = new("Label", typeof(RectTransform));
            labelObject.transform.SetParent(badge.transform, false);

            TextStyleSetting style = GetComponentInChildren<LocText>(true)?.textStyleSetting;
            label = labelObject.AddComponent<LocText>();
            SetTextStyleSetting.ApplyStyle(label, style);
            label.key = "";
            label.fontSize = 12f;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;

            RectTransform rect = label.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
