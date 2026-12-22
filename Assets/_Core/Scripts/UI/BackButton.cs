using UnityEngine;
using UnityEngine.UI;

namespace HexaBit.Core {
    public class BackButton : NavigableButton {
        [Header("Navigation")]
        [Tooltip("If true, the button calls GoBack automatically on click.")]
        [SerializeField] private bool callGoBackOnClick = true;

        protected override void Awake() {
            base.Awake();

            if (button == null) button = GetComponent<Button>();

            if (button != null && callGoBackOnClick) {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(GoBack);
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