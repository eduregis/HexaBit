using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace HexaBit.Core {
    public class HUDButton : NavigableButton, IPointerEnterHandler, IPointerExitHandler {
        [Header("UI References")]
        public Image backgroundImage;
        public Image selectionGlow;
        public TextMeshProUGUI labelText;

        [Header("Events")]
        [Tooltip("Called when the button receives focus.")]
        public UnityEvent OnFocusEvent;

        private bool isPointerHover;

        private void Reset() {
            button = GetComponent<Button>();
        }

        protected override void Awake() {
            base.Awake();

            // Ensure the glow starts hidden; it will be enabled when the button receives focus
            if (selectionGlow != null) {
                selectionGlow.gameObject.SetActive(false);
            }
        }

        private void OnEnable() {
            // Also reset when the button is re-enabled (e.g. returning to a screen)
            if (selectionGlow != null) {
                selectionGlow.gameObject.SetActive(IsFocused);
            }
        }

        public override void OnSelect(BaseEventData eventData) {
            base.OnSelect(eventData);
            if (selectionGlow != null) selectionGlow.gameObject.SetActive(true);
            OnFocusEvent?.Invoke();
        }

        public override void OnDeselect(BaseEventData eventData) {
            base.OnDeselect(eventData);
            if (!isPointerHover && selectionGlow != null) selectionGlow.gameObject.SetActive(false);
        }

        public override void SetSelected(bool selected) {
            base.SetSelected(selected);
            if (selectionGlow != null) selectionGlow.gameObject.SetActive(selected);
            if (selected) OnFocusEvent?.Invoke();
        }

        protected override void ApplyFocusVisual(bool focused) {
            base.ApplyFocusVisual(focused);
            if (selectionGlow != null) selectionGlow.gameObject.SetActive(focused);
        }

        public void OnPointerEnter(PointerEventData eventData) {
            isPointerHover = true;
            if (selectionGlow != null) selectionGlow.gameObject.SetActive(true);
        }

        public void OnPointerExit(PointerEventData eventData) {
            isPointerHover = false;
            if (!IsFocused && selectionGlow != null) selectionGlow.gameObject.SetActive(false);
        }
    }
}