using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace HexaBit.Core {
    public class GameOverUIManager : MonoBehaviour {
        [Header("UI References")]
        [SerializeField] private GameObject restartPanel;
        [SerializeField] private HUDButton restartButton;
        [SerializeField] private HUDButton quitButton;

        [Header("Navigation")]
        [Tooltip("Scene to load when quitting. Leave empty to use NavigationCoordinator's default or Character Select.")]
        [SerializeField] private SceneObject quitScene;

        private HUDButton[] _buttons;

        private void Awake() {
            _buttons = new HUDButton[] { restartButton, quitButton };

            if (restartPanel != null) restartPanel.SetActive(false);

            if (restartButton != null && restartButton.Button != null) {
                restartButton.Button.onClick.RemoveAllListeners();
                restartButton.Button.onClick.AddListener(RestartGame);
            }

            if (quitButton != null && quitButton.Button != null) {
                quitButton.Button.onClick.RemoveAllListeners();
                quitButton.Button.onClick.AddListener(QuitGame);
            }

            SetupSelectionListeners();
        }

        private void Start() {
            if (restartPanel != null) restartPanel.SetActive(true);

            if (restartButton != null && restartButton.Button != null && EventSystem.current != null) {
                EventSystem.current.SetSelectedGameObject(restartButton.Button.gameObject);
                SetSelectedButton(0);
            }
        }

        private void SetupSelectionListeners() {
            for (int i = 0; i < _buttons.Length; i++) {
                if (_buttons[i] == null || _buttons[i].Button == null) continue;

                EventTrigger trigger = _buttons[i].Button.gameObject.GetComponent<EventTrigger>();
                if (trigger == null)
                    trigger = _buttons[i].Button.gameObject.AddComponent<EventTrigger>();

                trigger.triggers.Clear();

                EventTrigger.Entry selectEntry = new EventTrigger.Entry();
                selectEntry.eventID = EventTriggerType.Select;
                int capturedIndex = i;
                selectEntry.callback.AddListener((data) => {
                    SetSelectedButton(capturedIndex);
                });
                trigger.triggers.Add(selectEntry);
            }
        }

        private void SetSelectedButton(int index) {
            for (int i = 0; i < _buttons.Length; i++) {
                if (_buttons[i] != null) {
                    _buttons[i].SetSelected(i == index);
                }
            }
        }

        public void RestartGame() {
            if (GameplayManager.Instance != null) {
                GameplayManager.Instance.SetTimerPaused(false);
            }
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void QuitGame() {
            Debug.Log("GameOverUIManager: QuitGame called");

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
                Debug.LogWarning("GameOverUIManager: quitScene not assigned. Loading default initial scene via NavigationCoordinator.");
                NavigationCoordinator.Instance.LoadInitialScene();
            } else {
                Debug.LogError("GameOverUIManager: NavigationCoordinator not found. Cannot change scene.");
            }
        }
    }
}