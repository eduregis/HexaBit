using UnityEngine;
using System.Collections.Generic;

namespace HexaBit.Core {
    public class GameSession : MonoBehaviour {
        public static GameSession Instance { get; private set; }

        [Header("Runtime Selection")]
        [SerializeField] private HeroData selectedHero;

        public HeroData SelectedHero => selectedHero;
        public bool HasSelection => selectedHero != null;

        private void Awake() {
            if (Instance != null && Instance != this) {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void SetSelectedHero(HeroData hero) {
            selectedHero = hero;
        }

        public void ClearSelection() {
            selectedHero = null;
        }
    }
}