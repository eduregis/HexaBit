using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

namespace HexaBit.Core {
    public class CharacterSelectManager : MonoBehaviour {
        [Header("Available Heroes")]
        [SerializeField] private List<HeroData> availableHeroes = new List<HeroData>();

        [Header("UI References")]
        [SerializeField] private Transform buttonsContainer;
        [SerializeField] private CharacterSelectButton characterSelectButtonPrefab;
        [SerializeField] private TMP_Text selectedHeroNameText;
        [SerializeField] private HUDButton confirmButton;

        [Header("Navigation")]
        [SerializeField] private SceneObject gameplayScene;

        private readonly List<CharacterSelectButton> spawnedButtons = new List<CharacterSelectButton>();
        private CharacterSelectButton currentFocusedButton;
        private HeroData focusedHero;
        private bool isConfirmFocused = false;

        public HeroData SelectedHero { get; private set; }

        private void Start() {
            SpawnButtons();

            if (GameSession.Instance != null) {
                GameSession.Instance.ClearSelection();
            }

            if (confirmButton != null) {
                if (confirmButton.button == null) {
                    confirmButton.button = confirmButton.GetComponent<Button>();
                }

                if (confirmButton.button != null) {
                    confirmButton.button.onClick.RemoveAllListeners();
                    confirmButton.button.onClick.AddListener(ConfirmSelection);

                    // Prevent navigation from leaving the confirm button back into the honeycomb
                    var nav = confirmButton.button.navigation;
                    nav.mode = Navigation.Mode.None;
                    confirmButton.button.navigation = nav;
                }

                confirmButton.SetSelected(false);
            }
        }

        private void Update() {
            // Back / Cancel: Circle (O) on PS4, B on Xbox, Esc/Backspace on keyboard
            bool backPressed = false;

            if (Keyboard.current != null) {
                if (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.backspaceKey.wasPressedThisFrame) {
                    backPressed = true;
                }
            }

            if (Gamepad.current != null) {
                if (Gamepad.current.buttonEast.wasPressedThisFrame) {
                    backPressed = true;
                }
            }

            if (backPressed && isConfirmFocused) {
                ReturnToHeroSelection();
            }
        }

        private void SpawnButtons() {
            foreach (var btn in spawnedButtons) {
                if (btn != null) Destroy(btn.gameObject);
            }
            spawnedButtons.Clear();

            if (characterSelectButtonPrefab == null || buttonsContainer == null) {
                Debug.LogError("CharacterSelectManager: Missing characterSelectButtonPrefab or buttonsContainer.");
                return;
            }

            foreach (var hero in availableHeroes) {
                if (hero == null) continue;

                CharacterSelectButton btn = Instantiate(characterSelectButtonPrefab, buttonsContainer);
                btn.Setup(hero);
                btn.OnHeroFocused.AddListener(HandleHeroFocused);
                btn.OnHeroConfirmed.AddListener(HandleHeroConfirmed);
                spawnedButtons.Add(btn);
            }

            if (spawnedButtons.Count > 0) {
                StartCoroutine(SelectFirstButtonNextFrame());
            }
        }

        private IEnumerator SelectFirstButtonNextFrame() {
            // Wait two frames so layout and the EventSystem input module are ready
            yield return null;
            yield return null;

            if (spawnedButtons.Count > 0 && spawnedButtons[0].Button != null) {
                if (EventSystem.current != null) {
                    EventSystem.current.SetSelectedGameObject(null);
                    EventSystem.current.SetSelectedGameObject(spawnedButtons[0].Button.gameObject);
                }
                HandleHeroFocused(spawnedButtons[0].HeroData);
            }
        }

        private void HandleHeroFocused(HeroData hero) {
            focusedHero = hero;
            SelectedHero = hero;
            currentFocusedButton = spawnedButtons.Find(b => b.HeroData == hero);

            if (selectedHeroNameText != null) {
                selectedHeroNameText.text = hero != null ? hero.heroName : string.Empty;
            }

            foreach (var btn in spawnedButtons) {
                btn.SetSelected(btn.HeroData == hero);
            }

            // While focusing a hero, the confirm button should not be glowing
            if (confirmButton != null) {
                confirmButton.SetSelected(false);
            }
        }

        private void HandleHeroConfirmed(HeroData hero) {
            HandleHeroFocused(hero);
            FocusConfirmButton();
        }

        private void FocusConfirmButton() {
            isConfirmFocused = true;

            // Turn off glow on the hero buttons
            foreach (var btn in spawnedButtons) {
                btn.SetSelected(false);
            }

            if (confirmButton != null) {
                confirmButton.SetSelected(true);

                if (EventSystem.current != null && confirmButton.button != null) {
                    EventSystem.current.SetSelectedGameObject(confirmButton.button.gameObject);
                }
            }
        }

        private void ReturnToHeroSelection() {
            isConfirmFocused = false;

            if (confirmButton != null) {
                confirmButton.SetSelected(false);
            }

            if (EventSystem.current != null) {
                EventSystem.current.SetSelectedGameObject(null);
            }

            CharacterSelectButton target = currentFocusedButton != null
                ? currentFocusedButton
                : (spawnedButtons.Count > 0 ? spawnedButtons[0] : null);

            if (target != null && target.Button != null && EventSystem.current != null) {
                EventSystem.current.SetSelectedGameObject(target.Button.gameObject);
                HandleHeroFocused(target.HeroData);
            }
        }

        public void ConfirmSelection() {
            if (SelectedHero == null) {
                Debug.LogWarning("CharacterSelectManager: No hero selected.");
                return;
            }

            if (GameSession.Instance != null) {
                GameSession.Instance.SetSelectedHero(SelectedHero);
            }

            if (NavigationCoordinator.Instance != null && gameplayScene != null) {
                NavigationCoordinator.Instance.LoadScene(gameplayScene);
            } else {
                Debug.LogError("CharacterSelectManager: NavigationCoordinator or gameplayScene is missing.");
            }
        }
    }
}