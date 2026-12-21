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

        [Header("Background Sprites")]
        [Tooltip("Sprite used when the button has no focus.")]
        [SerializeField] private Sprite normalBackgroundSprite;

        [Tooltip("Sprite used when the button has focus.")]
        [SerializeField] private Sprite focusedBackgroundSprite;

        [Tooltip("Sprite used when the hero is confirmed/selected (focus moved to the confirm group).")]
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
                portraitImage.sprite = data.icon;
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
            if (backgroundImage == null) return;

            Sprite target;

            if (isConfirmed && selectedBackgroundSprite != null) {
                target = selectedBackgroundSprite;
            } else if (isFocused && focusedBackgroundSprite != null) {
                target = focusedBackgroundSprite;
            } else {
                target = normalBackgroundSprite;
            }

            if (target != null) {
                backgroundImage.sprite = target;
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