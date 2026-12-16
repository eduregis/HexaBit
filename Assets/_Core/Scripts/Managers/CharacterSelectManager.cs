using UnityEngine;
using System.Collections.Generic;

namespace HexaBit.Core {
    public class CharacterSelectManager : MonoBehaviour {
        [Header("Available Heroes")]
        [SerializeField] private List<HeroData> availableHeroes = new List<HeroData>();

        [Header("UI References")]
        [SerializeField] private Transform buttonsContainer;
        [SerializeField] private CharacterSelectButton heroButtonPrefab;

        [Header("Navigation")]
        [SerializeField] private SceneObject gameplayScene;

        private readonly List<CharacterSelectButton> spawnedButtons = new List<CharacterSelectButton>();
        private CharacterSelectButton currentSelectedButton;

        public HeroData SelectedHero { get; private set; }

        private void Start() {
            SpawnButtons();

            if (GameSession.Instance != null) {
                GameSession.Instance.ClearSelection();
            }
        }

        private void SpawnButtons() {
            // Clear old buttons
            foreach (var btn in spawnedButtons) {
                if (btn != null) Destroy(btn.gameObject);
            }
            spawnedButtons.Clear();

            if (heroButtonPrefab == null || buttonsContainer == null) {
                Debug.LogError("CharacterSelectManager: Missing heroButtonPrefab or buttonsContainer.");
                return;
            }

            foreach (var hero in availableHeroes) {
                if (hero == null) continue;

                CharacterSelectButton btn = Instantiate(heroButtonPrefab, buttonsContainer);
                btn.Setup(hero);
                btn.OnHeroSelected.AddListener(HandleHeroSelected);
                spawnedButtons.Add(btn);
            }

            // Seleciona o primeiro por padrão
            if (spawnedButtons.Count > 0) {
                HandleHeroSelected(spawnedButtons[0].HeroData);
            }
        }

        private void HandleHeroSelected(HeroData hero) {
            SelectedHero = hero;

            foreach (var btn in spawnedButtons) {
                btn.SetSelected(btn.HeroData == hero);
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