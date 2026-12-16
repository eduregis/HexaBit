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
                var nav = button.navigation;
                nav.mode = Navigation.Mode.Automatic;
                button.navigation = nav;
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

        public void OnSelect(BaseEventData eventData) {
            SetSelected(true);
            OnHeroFocused?.Invoke(heroData);
        }

        public void OnDeselect(BaseEventData eventData) {
            SetSelected(false);
        }

        private void HandleClick() {
            OnHeroConfirmed?.Invoke(heroData);
        }
    }
}