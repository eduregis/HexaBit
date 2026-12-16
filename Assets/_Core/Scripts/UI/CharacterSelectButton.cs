using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace HexaBit.Core {
    public class CharacterSelectButton : MonoBehaviour, ISelectHandler, IDeselectHandler {
        [Header("UI References")]
        [SerializeField] private Image portraitImage;
        [SerializeField] private Button button;
        [SerializeField] private GameObject selectedHighlight;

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