using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace HexaBit.Core {
    /// <summary>
    /// Base class for buttons that participate in the focus navigation.
    /// Handles focus state and exposes the underlying Button.
    /// </summary>
    public class NavigableButton : MonoBehaviour, ISelectHandler, IDeselectHandler {
        [Header("Navigable Button")]
        [Tooltip("Optional explicit Button reference. If empty, it will try to get one on this object.")]
        [SerializeField] protected Button button;

        [Tooltip("Optional visual root that represents focus (glow, outline, highlight).")]
        [SerializeField] protected GameObject focusVisual;

        public Button Button {
            get => button != null ? button : (button = GetComponent<Button>());
            set => button = value;
        }

        public bool IsFocused { get; private set; }

        protected virtual void Awake() {
            if (button == null) button = GetComponent<Button>();

            // Ensure the focus visual starts hidden; it will be enabled on focus
            if (focusVisual != null) {
                focusVisual.SetActive(false);
            }
        }

        public virtual void OnSelect(BaseEventData eventData) {
            IsFocused = true;
            ApplyFocusVisual(true);
        }

        public virtual void OnDeselect(BaseEventData eventData) {
            IsFocused = false;
            ApplyFocusVisual(false);
        }

        protected virtual void ApplyFocusVisual(bool focused) {
            if (focusVisual != null) {
                focusVisual.SetActive(focused);
            }
        }

        /// <summary>
        /// Programmatically sets the visual focus state (used by navigation managers if needed).
        /// </summary>
        public virtual void SetSelected(bool selected) {
            IsFocused = selected;
            ApplyFocusVisual(selected);
        }
    }
}