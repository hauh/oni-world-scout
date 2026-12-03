using ProcGen;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


namespace WorldScout
{
    internal class TraitSelector : KMonoBehaviour
    {
        private enum State { Available, Selected, Blocked }

        private WorldTrait trait;
        private ProcGen.World asteroid;
        private MultiToggle toggle;
        private ToolTip tooltip;

        internal static void Create(GameObject prefab, GameObject parent, WorldTrait trait, ProcGen.World asteroid)
        {
            TraitSelector selector = Util.KInstantiate(prefab, parent).AddComponent<TraitSelector>();
            selector.trait = trait;
            selector.asteroid = asteroid;
            selector.tooltip = selector.GetComponent<ToolTip>();

            selector.SetupContent();
            selector.SetupToggle();
            selector.Refresh();

            selector.transform.localScale = Vector3.one;
            selector.gameObject.SetActive(true);
        }

        private void Refresh()
        {
            if (toggle.onClick == null)
                return;

            if (TraitsSelectionStore.IsSelected(asteroid, trait))
            {
                UpdateTooltip();
                toggle.ChangeState((int)State.Selected);
                return;
            }

            if (TraitsSelectionStore.IsMaxSelected(asteroid, out int max))
            {
                UpdateTooltip(max == 1
                    ? STRINGS.WORLDSCOUT.TRAIT_LIMIT_ONE.text
                    : string.Format(STRINGS.WORLDSCOUT.TRAIT_LIMIT.text, max));
                toggle.ChangeState((int)State.Blocked);
                return;
            }

            if (TraitsSelectionStore.HasConflict(asteroid, trait, out WorldTrait conflict))
            {
                UpdateTooltip(string.Format(STRINGS.WORLDSCOUT.TRAIT_CONFLICT.text, Strings.Get(conflict.name)));
                toggle.ChangeState((int)State.Blocked);
                return;
            }

            UpdateTooltip();
            toggle.ChangeState((int)State.Available);
        }

        private void UpdateTooltip(string hint = null)
        {
            string text = Strings.Get(trait.description);
            if (hint != null)
                text += $"\n\n<b>{hint}</b>";
            tooltip.SetSimpleTooltip(text);
        }

        private void OnClick()
        {
            bool changed = TraitsSelectionStore.IsSelected(asteroid, trait)
                ? TraitsSelectionStore.Remove(asteroid, trait)
                : TraitsSelectionStore.Add(asteroid, trait);

            if (changed)
                foreach (TraitSelector selector in transform.parent.GetComponentsInChildren<TraitSelector>())
                    selector.Refresh();
        }

        private void SetupContent()
        {
            HierarchyReferences refs = GetComponent<HierarchyReferences>();

            LocText name = refs.GetReference<LocText>("NameLabel");
            name.key = "";
            name.SetText($"<b><color=#{trait.colorHex}>{Strings.Get(trait.name)}</color></b>");
            name.enableAutoSizing = true;
            name.fontSizeMax = name.fontSize;
            name.textWrappingMode = TextWrappingModes.NoWrap;

            Transform labels = name.transform.parent;
            name.transform.SetParent(transform, false);
            Destroy(labels.gameObject);

            HorizontalLayoutGroup layout = GetComponent<HorizontalLayoutGroup>();
            layout.spacing = 8f;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.padding = new RectOffset(10, 10, 0, 0);

            LayoutElement flexible = name.GetComponent<LayoutElement>();
            flexible.preferredWidth = 0f;
            flexible.flexibleWidth = 1f;

            Image icon = refs.GetReference<Image>("Icon");
            icon.color = Util.ColorFromHex(trait.colorHex);
            icon.sprite = Assets.GetSprite(System.IO.Path.GetFileName(trait.filePath)) ?? icon.sprite;
            icon.raycastTarget = false;
        }

        private void SetupToggle()
        {
            Image background = gameObject.AddComponent<Image>();
            background.sprite = Assets.GetSprite("web_rounded");
            background.type = Image.Type.Sliced;
            background.raycastTarget = true;

            toggle = gameObject.AddComponent<MultiToggle>();
            toggle.toggle_image = background;
            toggle.onClick = OnClick;

            ToggleState available = new()
            {
                sprite = background.sprite,
                color = SelectorColors.Available,
                color_on_hover = SelectorColors.AvailableHover,
                use_color_on_hover = true,
                on_click_override_sound_path = "",
                additional_display_settings = []
            };
            ToggleState selected = available with { color = SelectorColors.Selected, use_color_on_hover = false };
            ToggleState blocked = available with { color = SelectorColors.Blocked, use_color_on_hover = false };
            toggle.states = [available, selected, blocked];

            if (TraitsCatalog.IsGuaranteed(asteroid, trait))
            {
                toggle.onClick = null;
                toggle.ChangeState((int)State.Selected);
                UpdateTooltip(STRINGS.WORLDSCOUT.TRAIT_GUARANTEED.text);
            }
        }
    }
}
