using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace HexaBit.Core {
    public class CharacterSelectButton : NavigableButton {
        [Header("UI References")]
        [SerializeField] private Image portraitShadowImage;
        [SerializeField] private Image portraitImage;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private GameObject selectedHighlight;

        [Header("Background Sprites")]
        [SerializeField] private Sprite normalBackgroundSprite;
        [SerializeField] private Sprite selectedBackgroundSprite;

        [Header("Events")]
        public UnityEvent<HeroData> OnHeroFocused;
        public UnityEvent<HeroData> OnHeroConfirmed;

        private HeroData heroData;
        private bool isConfirmed;

        public HeroData HeroData => heroData;

        protected override void Awake() {
            base.Awake(); // sets up button from NavigableButton

            if (Button != null) {
                Button.onClick.AddListener(HandleClick);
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

        public void SetConfirmed(bool confirmed) {
            isConfirmed = confirmed;
            RefreshVisual();
        }

        public override void OnSelect(BaseEventData eventData) {
            base.OnSelect(eventData);
            RefreshVisual();
            OnHeroFocused?.Invoke(heroData);
        }

        public override void OnDeselect(BaseEventData eventData) {
            base.OnDeselect(eventData);
            RefreshVisual();
        }

        protected override void ApplyFocusVisual(bool focused) {
            base.ApplyFocusVisual(focused);
            if (selectedHighlight != null) {
                selectedHighlight.SetActive(focused);
            }
        }

        private void RefreshVisual() {
            if (backgroundImage != null) {
                Sprite target = isConfirmed && selectedBackgroundSprite != null
                    ? selectedBackgroundSprite
                    : normalBackgroundSprite;

                if (target != null) {
                    backgroundImage.sprite = target;
                }
            }
        }

        private void HandleClick() {
            OnHeroConfirmed?.Invoke(heroData);
        }
    }
}