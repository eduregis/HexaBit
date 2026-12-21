using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace HexaBit.Core {
    public class CharacterSelectButton : MonoBehaviour, ISelectHandler, IDeselectHandler {
        [Header("UI References")]
        [SerializeField] private Image portraitShadowImage;
        [SerializeField] private Image portraitImage;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Button button;
        [SerializeField] private GameObject selectedHighlight;

        [Header("Background Sprites")]
        [Tooltip("Sprite used when this hero is not confirmed.")]
        [SerializeField] private Sprite normalBackgroundSprite;

        [Tooltip("Sprite used when this hero is confirmed (focus moved to the confirm group).")]
        [SerializeField] private Sprite selectedBackgroundSprite;

        [Header("Events")]
        public UnityEvent<HeroData> OnHeroFocused;
        public UnityEvent<HeroData> OnHeroConfirmed;

        private HeroData heroData;
        private bool isFocused;
        private bool isConfirmed;

        public HeroData HeroData => heroData;
        public Button Button => button;

        private void Awake() {
            if (button == null) button = GetComponent<Button>();
            if (button != null) {
                button.onClick.AddListener(HandleClick);
            }

            RefreshVisual();
        }

        public void Setup(HeroData data) {
            heroData = data;

            if (portraitImage != null && data != null) {
                portraitImage.sprite = data.portrait;
            }

            if (portraitShadowImage != null && data != null) {
                portraitShadowImage.sprite = data.portraitShadow;
                portraitShadowImage.enabled = data.portraitShadow != null;
            }
        }

        public void SetSelected(bool selected) {
            isFocused = selected;
            RefreshVisual();
        }

        /// <summary>
        /// Controls the persistent selected background sprite while the hero is confirmed
        /// (focus is on the confirm button / tabs group).
        /// </summary>
        public void SetConfirmed(bool confirmed) {
            isConfirmed = confirmed;
            RefreshVisual();
        }

        private void RefreshVisual() {
            // Highlight object only reacts to focus
            if (selectedHighlight != null) {
                selectedHighlight.SetActive(isFocused);
            }

            // Background image reacts to confirmed/selected state
            if (backgroundImage != null) {
                Sprite target = isConfirmed && selectedBackgroundSprite != null
                    ? selectedBackgroundSprite
                    : normalBackgroundSprite;

                if (target != null) {
                    backgroundImage.sprite = target;
                }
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