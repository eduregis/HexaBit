using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace HexaBit.Core {
    [RequireComponent(typeof(Button))]
    public class TabButton : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler, IPointerExitHandler {
        [Header("Visual References")]
        [Tooltip("Image that displays the 9-sliced background.")]
        [SerializeField] private Image backgroundImage;

        [Header("9-Sliced Sprites")]
        [Tooltip("Sprite used when the tab is not focused.")]
        [SerializeField] private Sprite normalSprite;

        [Tooltip("Sprite used when the tab is focused/selected.")]
        [SerializeField] private Sprite selectedSprite;

        [Header("Events")]
        public UnityEngine.Events.UnityEvent OnTabFocused;
        public UnityEngine.Events.UnityEvent OnTabClicked;

        private Button button;
        private bool isSelected;

        public Button Button => button;

        private void Awake() {
            button = GetComponent<Button>();

            if (backgroundImage == null) {
                backgroundImage = GetComponent<Image>();
            }

            if (button != null) {
                button.onClick.AddListener(HandleClick);
                // Keep the button's Transition as None or ColorTint handled by us; we manage the sprite.
            }

            ApplyVisual(false);
        }

        public void OnSelect(BaseEventData eventData) {
            isSelected = true;
            ApplyVisual(true);
            OnTabFocused?.Invoke();
        }

        public void OnDeselect(BaseEventData eventData) {
            isSelected = false;
            ApplyVisual(false);
        }

        // Optional: mouse hover highlights the tab like focus, without changing EventSystem selection
        public void OnPointerEnter(PointerEventData eventData) {
            if (!isSelected) ApplyVisual(true);
        }

        public void OnPointerExit(PointerEventData eventData) {
            if (!isSelected) ApplyVisual(false);
        }

        private void ApplyVisual(bool focused) {
            if (backgroundImage == null) return;

            Sprite target = focused ? selectedSprite : normalSprite;
            if (target != null) {
                backgroundImage.sprite = target;
            }
        }

        private void HandleClick() {
            OnTabClicked?.Invoke();
        }
    }
}