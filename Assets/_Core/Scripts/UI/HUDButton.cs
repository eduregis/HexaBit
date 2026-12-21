using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace HexaBit.Core {
    public class HUDButton : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler, IPointerExitHandler {
        [Header("UI References")]
        public Image backgroundImage;
        public Image selectionGlow;
        public TextMeshProUGUI labelText;

        [Header("Events")]
        [Tooltip("Called when the button receives focus.")]
        public UnityEvent OnFocusEvent;

        public Button button;

        private bool isFocused;

        private void Awake() {
            if (button == null) button = GetComponent<Button>();

            // Initial state: glow off unless something else turns it on
            SetSelected(false);
        }

        public void OnSelect(BaseEventData eventData) {
            SetSelected(true);
        }

        public void OnDeselect(BaseEventData eventData) {
            SetSelected(false);
        }

        public void OnPointerEnter(PointerEventData eventData) {
            if (!isFocused) {
                if (selectionGlow != null) selectionGlow.gameObject.SetActive(true);
            }
        }

        public void OnPointerExit(PointerEventData eventData) {
            if (!isFocused) {
                if (selectionGlow != null) selectionGlow.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// Enables or disables the selection glow to indicate focus.
        /// </summary>
        public void SetSelected(bool isSelected) {
            isFocused = isSelected;

            if (selectionGlow != null) {
                if (isSelected) OnFocusEvent?.Invoke();
                selectionGlow.gameObject.SetActive(isSelected);
            }
        }
    }
}