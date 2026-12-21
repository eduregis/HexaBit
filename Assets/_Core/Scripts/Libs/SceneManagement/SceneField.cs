using System;
using UnityEngine;

namespace HexaBit.Core {
    [Serializable]
    public class SceneField {
        [SerializeField] private string sceneName;
        [SerializeField] private string sceneGUID;

        public string SceneName => sceneName;
        public string SceneGUID => sceneGUID;

        public static implicit operator string(SceneField scene) => scene?.SceneName;
    }
}