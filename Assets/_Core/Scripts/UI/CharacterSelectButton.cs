using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace HexaBit.Core {
    public class CharacterSelectButton : MonoBehaviour, ISelectHandler, IDeselectHandler {
        [Header("UI References")]
        [SerializeField] private Image portraitImage;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Button button;
        [SerializeField] private GameObject selectedHighlight;

        [Header("Background Colors")]
        [Tooltip("Color used when this hero is confirmed and the focus is on the confirm group.")]
        [SerializeField] private Color selectedBackgroundColor = new Color(1f, 0.85f, 0.2f, 1f);

        private Color normalBackgroundColor;
        private bool isConfirmed;

        [Header("Events")]
        public UnityEvent<HeroData> OnHeroFocused;
        public UnityEvent<HeroData> OnHeroConfirmed;

        private HeroData heroData;

        public HeroData HeroData => heroData;
        public Button Button => button;

        private void Awake() {
            if (button == null) button = GetComponent<Button>();
            if (button != null) {
                button.onClick.AddListener(HandleClick);
            }

            if (backgroundImage != null) {
                normalBackgroundColor = backgroundImage.color;
            }
        }

        public void Setup(HeroData data) {
            heroData = data;
            if (portraitImage != null && data != null) {
                portraitImage.sprite = data.icon;
            }
        }

        public void SetSelected(bool selected) {
            if (selectedHighlight != null) {
                selectedHighlight.SetActive(selected);
            }
        }

        /// <summary>
        /// Controls the persistent background tint while the hero is confirmed
        /// (focus is on the confirm button / tabs group).
        /// </summary>
        public void SetConfirmed(bool confirmed) {
            isConfirmed = confirmed;

            if (backgroundImage != null) {
                backgroundImage.color = confirmed ? selectedBackgroundColor : normalBackgroundColor;
            }
        }

        // Called by EventSystem when navigated to
        public void OnSelect(BaseEventData eventData) {
            SetSelected(true);
            OnHeroFocused?.Invoke(heroData);
        }

        // Called by EventSystem when navigating away
        public void OnDeselect(BaseEventData eventData) {
            SetSelected(false);
        }

        private void HandleClick() {
            OnHeroConfirmed?.Invoke(heroData);
        }
    }
}