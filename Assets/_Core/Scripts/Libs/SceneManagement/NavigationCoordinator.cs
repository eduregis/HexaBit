using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HexaBit.Core {
    public class NavigationCoordinator : MonoBehaviour {
        public static NavigationCoordinator Instance { get; private set; }

        [SerializeField] private SceneObject initialScene;

        [Header("All Scene Objects (for history lookup)")]
        [SerializeField] private List<SceneObject> allSceneObjects = new List<SceneObject>();

        // Static so the history survives even if a new instance is created (e.g. Play directly in a scene)
        private static readonly Stack<SceneObject> history = new Stack<SceneObject>();

        private void Awake() {
            if (Instance != null && Instance != this) {
                // A persistent instance already exists: destroy this duplicate without touching history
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

            SceneObject current = FindSceneObjectForScene(SceneManager.GetActiveScene().name);
            if (current != null) {
                history.Push(current);
                Debug.Log($"[Nav] Pushed '{current.name}' to history. Count: {history.Count}");
            } else {
                Debug.LogWarning($"NavigationCoordinator: Could not find SceneObject for current scene '{SceneManager.GetActiveScene().name}'. History not updated.");
            }

            Debug.Log($"[Nav] Loading {scene.SceneData.Scene.SceneName}. Current scene: {SceneManager.GetActiveScene().name}");
            SceneManager.LoadScene(scene);
        }

        public void LoadInitialScene() {
            if (initialScene == null) {
                Debug.LogError("NavigationCoordinator: Initial Scene is not assigned!");
                return;
            }

            history.Clear();
            SceneManager.LoadScene(initialScene);
        }

        public void GoBack() {
            Debug.Log($"[Nav] GoBack called. History count: {history.Count}");

            if (history.Count == 0) {
                Debug.LogWarning("NavigationCoordinator: No previous scene to go back to. Loading initial scene.");
                LoadInitialScene();
                return;
            }

            SceneObject previous = history.Pop();
            Debug.Log($"[Nav] Going back to {previous.SceneData.Scene.SceneName}. Remaining history: {history.Count}");
            SceneManager.LoadScene(previous);
        }

        private SceneObject FindSceneObjectForScene(string sceneName) {
            if (string.IsNullOrEmpty(sceneName)) return null;

            foreach (var sceneObj in allSceneObjects) {
                if (sceneObj != null && sceneObj.SceneData != null && sceneObj.SceneData.Scene != null) {
                    if (sceneObj.SceneData.Scene.SceneName == sceneName) {
                        return sceneObj;
                    }
                }
            }
            return null;
        }
    }
}