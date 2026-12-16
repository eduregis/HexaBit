using UnityEngine;
using UnityEngine.SceneManagement;

namespace HexaBit.Core {
    public class NavigationCoordinator : MonoBehaviour {
        public static NavigationCoordinator Instance { get; private set; }

        [SerializeField] private SceneObject initialScene;

        private void Awake() {
            if (Instance != null && Instance != this) {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void LoadScene(SceneObject scene) {
            if (scene == null) {
                Debug.LogError("NavigationCoordinator: SceneObject is null!");
                return;
            }

            SceneManager.LoadScene(scene);
        }

        public void LoadInitialScene() {
            LoadScene(initialScene);
        }
    }
}