using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace HexaBit.Core {
    public class CharacterSelectDetailsUI : MonoBehaviour {
        [Header("Tabs")]
        [SerializeField] private TabButton portraitTab;
        [SerializeField] private TabButton statsTab;
        [SerializeField] private TabButton infoTab;

        [Header("Background")]
        [Tooltip("Background image that sits between the active tab (in front) and inactive tabs (behind).")]
        [SerializeField] private Image background;

        [SerializeField] private GameObject portraitPanel;
        [SerializeField] private GameObject statsPanel;
        [SerializeField] private GameObject infoPanel;

        [Header("Portrait Tab")]
        [SerializeField] private Image portraitImage;

        [Header("Stats Tab")]
        [Tooltip("Single TMP text showing formatted stats. Can be replaced by individual fields later.")]
        [SerializeField] private TMP_Text statsText;

        [Header("Info Tab")]
        [SerializeField] private Image startingWeaponIcon;
        [SerializeField] private TMP_Text startingWeaponNameText;
        [SerializeField] private TMP_Text startingWeaponDescriptionText;
        [SerializeField] private TMP_Text flavorTextLabel;

        public Button PortraitTabButton => portraitTab != null ? portraitTab.Button : null;
        public Button StatsTabButton => statsTab != null ? statsTab.Button : null;
        public Button InfoTabButton => infoTab != null ? infoTab.Button : null;
        public int CurrentTabIndex { get; private set; } = 0;

        private HeroData currentHero;

        private void Awake() {
            if (portraitTab != null) portraitTab.OnTabFocused.AddListener(() => ShowTab(0));
            if (statsTab != null) statsTab.OnTabFocused.AddListener(() => ShowTab(1));
            if (infoTab != null) infoTab.OnTabFocused.AddListener(() => ShowTab(2));

            ShowTab(0);
        }

        public void SetHero(HeroData hero) {
            currentHero = hero;

            if (hero == null) {
                Clear();
                return;
            }

            // Portrait tab
            if (portraitImage != null) {
                portraitImage.sprite = hero.portrait;
                portraitImage.enabled = hero.portrait != null;
            }

            // Stats tab
            if (statsText != null) {
                statsText.text =
                    $"Max Health: {hero.maxHealth}\n" +
                    $"Move Speed: {hero.moveSpeed:0.##}\n" +
                    $"Armor: {hero.armor}\n" +
                    $"Damage Multiplier: {hero.damageMultiplier:0.##}\n" +
                    $"Projectile Speed: {hero.projectileSpeedMultiplier:0.##}\n" +
                    $"Growth Multiplier: {hero.growthMultiplier:0.##}";
            }

            // Info tab: starting weapon + flavor text
            WeaponData weapon = hero.startingWeapon;

            if (startingWeaponIcon != null) {
                startingWeaponIcon.sprite = weapon != null ? weapon.icon : null;
                startingWeaponIcon.enabled = weapon != null && weapon.icon != null;
            }

            if (startingWeaponNameText != null) {
                startingWeaponNameText.text = weapon != null && weapon.localizedName != null
                    ? weapon.localizedName.GetLocalizedString()
                    : string.Empty;
            }

            if (startingWeaponDescriptionText != null) {
                startingWeaponDescriptionText.text = weapon != null && weapon.localizedDescription != null
                    ? weapon.localizedDescription.GetLocalizedString()
                    : string.Empty;
            }

            if (flavorTextLabel != null) {
                flavorTextLabel.text = hero.flavorText != null && !hero.flavorText.IsEmpty
                    ? hero.flavorText.GetLocalizedString()
                    : string.Empty;
            }
        }

        public void ShowTab(int index) {
            CurrentTabIndex = Mathf.Clamp(index, 0, 2);

            if (portraitPanel != null) portraitPanel.SetActive(CurrentTabIndex == 0);
            if (statsPanel != null) statsPanel.SetActive(CurrentTabIndex == 1);
            if (infoPanel != null) infoPanel.SetActive(CurrentTabIndex == 2);

            UpdateTabSiblingOrder();
        }

        /// <summary>
        /// Keeps the active tab in front of the background and the inactive tabs behind it.
        /// </summary>
        private void UpdateTabSiblingOrder() {
            if (background == null) return;

            Transform bgTransform = background.transform;
            int bgIndex = bgTransform.GetSiblingIndex();

            TabButton activeTab = GetTabByIndex(CurrentTabIndex);

            // Move inactive tabs behind the background, active tab in front
            foreach (var tab in new[] { portraitTab, statsTab, infoTab }) {
                if (tab == null) continue;

                if (tab == activeTab) {
                    tab.transform.SetAsLastSibling();
                } else {
                    // Place behind the background (index lower than bgIndex)
                    tab.transform.SetSiblingIndex(Mathf.Max(0, bgIndex - 1));
                }
            }
        }

        private TabButton GetTabByIndex(int index) {
            switch (index) {
                case 0: return portraitTab;
                case 1: return statsTab;
                case 2: return infoTab;
                default: return portraitTab;
            }
        }

        private void Clear() {
            if (portraitImage != null) portraitImage.enabled = false;
            if (statsText != null) statsText.text = string.Empty;
            if (startingWeaponIcon != null) startingWeaponIcon.enabled = false;
            if (startingWeaponNameText != null) startingWeaponNameText.text = string.Empty;
            if (startingWeaponDescriptionText != null) startingWeaponDescriptionText.text = string.Empty;
            if (flavorTextLabel != null) flavorTextLabel.text = string.Empty;
        }
    }
}