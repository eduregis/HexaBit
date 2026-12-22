using UnityEngine;
using UnityEngine.UI;

namespace HexaBit.Core {
    public class BackButton : NavigableButton {
        [Header("Navigation")]
        [Tooltip("If true, the button calls GoBack automatically on click.")]
        [SerializeField] private bool callGoBackOnClick = true;

        [Header("Visual References")]
        [Tooltip("Image whose sprite will be swapped when focused. If empty, uses the Button's targetGraphic if it is an Image.")]
        [SerializeField] private Image backgroundImage;

        [Tooltip("Sprite used when the button is not focused.")]
        [SerializeField] private Sprite normalSprite;

        [Tooltip("Sprite used when the button is focused.")]
        [SerializeField] private Sprite focusedSprite;

        protected override void Awake() {
            base.Awake();

            if (button == null) button = GetComponent<Button>();

            if (backgroundImage == null && button != null && button.targetGraphic is Image img) {
                backgroundImage = img;
            }

            if (button != null && callGoBackOnClick) {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(GoBack);
            }

            // Apply the initial (unfocused) visual
            ApplyFocusVisual(false);
        }

        protected override void ApplyFocusVisual(bool focused) {
            base.ApplyFocusVisual(focused);

            if (backgroundImage == null) return;

            Sprite target = focused && focusedSprite != null ? focusedSprite : normalSprite;
            if (target != null) {
                backgroundImage.sprite = target;
            }
        }

        public void GoBack() {
            if (NavigationCoordinator.Instance != null) {
                NavigationCoordinator.Instance.GoBack();
            } else {
                Debug.LogError("BackButton: NavigationCoordinator not found.");
            }
        }
    }
}