using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

namespace HexaBit.Core {
    public class CharacterSelectButton : MonoBehaviour {
        [Header("UI References")]
        [SerializeField] private Image portraitImage;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private Button button;
        [SerializeField] private GameObject selectedHighlight;

        [Header("Events")]
        public UnityEvent<HeroData> OnHeroSelected;

        private HeroData heroData;

        public HeroData HeroData => heroData;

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
            if (nameText != null && data != null) nameText.text = data.heroName;
        }

        public void SetSelected(bool selected) {
            if (selectedHighlight != null) {
                selectedHighlight.SetActive(selected);
            }
        }

        private void HandleClick() {
            OnHeroSelected?.Invoke(heroData);
        }
    }
}