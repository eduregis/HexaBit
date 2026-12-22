using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace HexaBit.Core {
    public class PauseUIManager : MonoBehaviour {
        [Header("UI References")]
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private HUDButton resumeButton;
        [SerializeField] private HUDButton restartButton;
        [SerializeField] private HUDButton quitButton;

        [Header("Navigation")]
        [Tooltip("Scene to load when quitting. Leave empty to use NavigationCoordinator's default or Character Select.")]
        [SerializeField] private SceneObject quitScene;

        private HUDButton[] _buttons;
        private bool _isClosing = false;

        private void Awake() {
            _buttons = new HUDButton[] { resumeButton, restartButton, quitButton };

            if (pausePanel != null) pausePanel.SetActive(false);

            if (resumeButton != null && resumeButton.Button != null) {
                resumeButton.Button.onClick.RemoveAllListeners();
                resumeButton.Button.onClick.AddListener(ClosePauseMenu);
            }

            if (restartButton != null && restartButton.Button != null) {
                restartButton.Button.onClick.RemoveAllListeners();
                restartButton.Button.onClick.AddListener(RestartGame);
            }

            if (quitButton != null && quitButton.Button != null) {
                quitButton.Button.onClick.RemoveAllListeners();
                quitButton.Button.onClick.AddListener(QuitGame);
            }
        }

        private void Start() {
            if (pausePanel != null) pausePanel.SetActive(true);

            // Ensure automatic navigation for the pause buttons
            foreach (var btn in _buttons) {
                if (btn == null || btn.Button == null) continue;
                var nav = btn.Button.navigation;
                nav.mode = Navigation.Mode.Automatic;
                btn.Button.navigation = nav;
            }

            if (resumeButton != null && resumeButton.Button != null && EventSystem.current != null) {
                EventSystem.current.SetSelectedGameObject(resumeButton.Button.gameObject);
            }
        }

        public void ClosePauseMenu() {
            if (_isClosing) return;
            _isClosing = true;

            UIFadeEffect fade = GetComponent<UIFadeEffect>();
            if (fade != null) {
                fade.FadeOut();
            } else {
                FinishClose();
            }
        }

        public void FinishClose() {
            Time.timeScale = 1f;

            if (GameplayManager.Instance != null) {
                GameplayManager.Instance.SetTimerPaused(false);
            }

            if (EventSystem.current != null) {
                EventSystem.current.SetSelectedGameObject(null);
            }

            Destroy(gameObject);
        }

        public void RestartGame() {
            Time.timeScale = 1f;
            if (GameplayManager.Instance != null) GameplayManager.Instance.SetTimerPaused(false);

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void QuitGame() {
            Debug.Log("PauseUIManager: QuitGame called");

            // Make sure the game is unpaused before leaving
            Time.timeScale = 1f;
            if (GameplayManager.Instance != null) {
                GameplayManager.Instance.SetTimerPaused(false);
            }

            // Clear any selected hero so returning to select starts fresh
            if (GameSession.Instance != null) {
                GameSession.Instance.ClearSelection();
            }

            // Navigate to the configured quit scene (or fallback to Character Select via NavigationCoordinator)
            if (quitScene != null && NavigationCoordinator.Instance != null) {
                NavigationCoordinator.Instance.LoadScene(quitScene);
            } else if (NavigationCoordinator.Instance != null) {
                Debug.LogWarning("PauseUIManager: quitScene not assigned. Loading default initial scene via NavigationCoordinator.");
                NavigationCoordinator.Instance.LoadInitialScene();
            } else {
                Debug.LogError("PauseUIManager: NavigationCoordinator not found. Cannot change scene.");
            }
        }
    }
}