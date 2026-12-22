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
        [SerializeField] private CharacterSelectDetailsUI detailsUI;

        [Header("Navigation")]
        [SerializeField] private SceneObject gameplayScene;
        [SerializeField] private BackButton backButton;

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
                if (confirmButton.Button != null) {
                    confirmButton.Button.onClick.RemoveAllListeners();
                    confirmButton.Button.onClick.AddListener(ConfirmSelection);
                }
            }

            // Start with hero group active
            SetGroupNavigation(true);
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

            if (backPressed) {
                if (isConfirmFocused) {
                    ReturnToHeroSelection();
                } else {
                    // Focus is on the hero selection honeycomb: go back to the previous screen
                    if (NavigationCoordinator.Instance != null) {
                        NavigationCoordinator.Instance.GoBack();
                    } else {
                        Debug.LogError("CharacterSelectManager: NavigationCoordinator not found.");
                    }
                }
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

            if (detailsUI != null) {
                detailsUI.SetHero(hero);
            }

            foreach (var btn in spawnedButtons) {
                btn.SetSelected(btn.HeroData == hero);
                btn.SetConfirmed(false);
            }
        }

        private void HandleHeroConfirmed(HeroData hero) {
            HandleHeroFocused(hero);
            FocusConfirmButton();
        }

        private void FocusConfirmButton() {
            isConfirmFocused = true;

            SetGroupNavigation(false);

            foreach (var btn in spawnedButtons) {
                btn.SetSelected(false);
                btn.SetConfirmed(btn.HeroData == SelectedHero);
            }

            if (confirmButton != null && EventSystem.current != null && confirmButton.Button != null) {
                EventSystem.current.SetSelectedGameObject(confirmButton.Button.gameObject);
            }
        }

        private void ReturnToHeroSelection() {
            isConfirmFocused = false;

            SetGroupNavigation(true);

            if (EventSystem.current != null) {
                EventSystem.current.SetSelectedGameObject(null);
            }

            foreach (var btn in spawnedButtons) {
                btn.SetConfirmed(false);
            }

            CharacterSelectButton target = currentFocusedButton != null
                ? currentFocusedButton
                : (spawnedButtons.Count > 0 ? spawnedButtons[0] : null);

            if (target != null && target.Button != null && EventSystem.current != null) {
                EventSystem.current.SetSelectedGameObject(target.Button.gameObject);
                HandleHeroFocused(target.HeroData);
            }
        }

        /// <summary>
        /// Enables automatic navigation on one group and disables it on the other.
        /// </summary>
        private void SetGroupNavigation(bool heroGroupActive) {
            // Hero buttons
            foreach (var btn in spawnedButtons) {
                if (btn == null || btn.Button == null) continue;
                var nav = btn.Button.navigation;
                nav.mode = heroGroupActive ? Navigation.Mode.Automatic : Navigation.Mode.None;
                btn.Button.navigation = nav;
            }

            // Back button belongs to the hero selection group
            if (backButton != null && backButton.Button != null) {
                var backNav = backButton.Button.navigation;
                backNav.mode = heroGroupActive ? Navigation.Mode.Automatic : Navigation.Mode.None;
                backButton.Button.navigation = backNav;
            }

            // Confirm button + tabs
            if (heroGroupActive) {
                SetNavigationMode(confirmButton != null ? confirmButton.Button : null, Navigation.Mode.None);

                if (detailsUI != null) {
                    SetNavigationMode(detailsUI.PortraitTabButton, Navigation.Mode.None);
                    SetNavigationMode(detailsUI.StatsTabButton, Navigation.Mode.None);
                    SetNavigationMode(detailsUI.InfoTabButton, Navigation.Mode.None);
                }
            } else {
                SetupConfirmGroupNavigation();
            }
        }

        private void SetupConfirmGroupNavigation() {
            Button confirmBtn = confirmButton != null ? confirmButton.Button : null;
            Button portraitTab = detailsUI != null ? detailsUI.PortraitTabButton : null;
            Button statsTab = detailsUI != null ? detailsUI.StatsTabButton : null;
            Button infoTab = detailsUI != null ? detailsUI.InfoTabButton : null;

            // Confirm button: Up goes to the currently active tab (or Portrait by default)
            if (confirmBtn != null) {
                var nav = new Navigation {
                    mode = Navigation.Mode.Explicit,
                    selectOnUp = GetActiveTabButton(portraitTab, statsTab, infoTab) ?? portraitTab,
                    selectOnDown = null,
                    selectOnLeft = null,
                    selectOnRight = null
                };
                confirmBtn.navigation = nav;
            }

            // Tabs: horizontal navigation between tabs + Down goes to Confirm
            if (portraitTab != null) {
                var nav = new Navigation {
                    mode = Navigation.Mode.Explicit,
                    selectOnUp = null,
                    selectOnDown = confirmBtn,
                    selectOnLeft = null,
                    selectOnRight = statsTab
                };
                portraitTab.navigation = nav;
            }

            if (statsTab != null) {
                var nav = new Navigation {
                    mode = Navigation.Mode.Explicit,
                    selectOnUp = null,
                    selectOnDown = confirmBtn,
                    selectOnLeft = portraitTab,
                    selectOnRight = infoTab
                };
                statsTab.navigation = nav;
            }

            if (infoTab != null) {
                var nav = new Navigation {
                    mode = Navigation.Mode.Explicit,
                    selectOnUp = null,
                    selectOnDown = confirmBtn,
                    selectOnLeft = statsTab,
                    selectOnRight = null
                };
                infoTab.navigation = nav;
            }
        }

        private Button GetActiveTabButton(Button portraitTab, Button statsTab, Button infoTab) {
            if (detailsUI == null) return portraitTab;

            switch (detailsUI.CurrentTabIndex) {
                case 0: return portraitTab;
                case 1: return statsTab;
                case 2: return infoTab;
                default: return portraitTab;
            }
        }

        private void SetNavigationMode(Button button, Navigation.Mode mode) {
            if (button == null) return;
            var nav = button.navigation;
            nav.mode = mode;
            button.navigation = nav;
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