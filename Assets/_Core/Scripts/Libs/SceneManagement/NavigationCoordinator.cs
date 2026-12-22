using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HexaBit.Core {
    public class NavigationCoordinator : MonoBehaviour {
        public static NavigationCoordinator Instance { get; private set; }

        [SerializeField] private SceneObject initialScene;

        private readonly Stack<SceneObject> history = new Stack<SceneObject>();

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

            string currentSceneName = SceneManager.GetActiveScene().name;
            SceneObject current = FindSceneObjectForScene(currentSceneName);
            Debug.Log($"[Nav] Loading {scene.SceneData.Scene.SceneName}. Current scene: {currentSceneName}, found SceneObject: {(current != null ? current.name : "NULL")}");
            if (current != null) {
                history.Push(current);
            }

            SceneManager.LoadScene(scene);
        }

        public void GoBack() {
            Debug.Log($"[Nav] GoBack called. History count: {history.Count}");
            if (history.Count == 0) {
                Debug.LogWarning("NavigationCoordinator: No previous scene to go back to. Loading initial scene.");
                LoadInitialScene();
                return;
            }

            SceneObject previous = history.Pop();
            Debug.Log($"[Nav] Going back to {previous.SceneData.Scene.SceneName}");
            SceneManager.LoadScene(previous);
        }

        public void LoadInitialScene() {
            if (initialScene == null) {
                Debug.LogError("NavigationCoordinator: Initial Scene is not assigned!");
                return;
            }

            history.Clear();
            SceneManager.LoadScene(initialScene);
        }

        /// <summary>
        /// Finds a SceneObject asset that points to the given scene name.
        /// This lets us push the current scene into history without needing a reference to its SceneObject.
        /// </summary>
        private SceneObject FindSceneObjectForScene(string sceneName) {
            if (string.IsNullOrEmpty(sceneName)) return null;

            // Load all SceneObject assets from Resources or use a serialized list of all SceneObjects.
            // For simplicity, we use a serialized list of all SceneObjects in the project.
            foreach (var sceneObj in allSceneObjects) {
                if (sceneObj != null && sceneObj.SceneData != null && sceneObj.SceneData.Scene != null) {
                    if (sceneObj.SceneData.Scene.SceneName == sceneName) {
                        return sceneObj;
                    }
                }
            }
            return null;
        }

        [Header("All Scene Objects (for history lookup)")]
        [SerializeField] private List<SceneObject> allSceneObjects = new List<SceneObject>();
    }
}