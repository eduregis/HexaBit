using UnityEngine;

namespace HexaBit.Core {
    [CreateAssetMenu(fileName = "[scene] New Scene Object", menuName = "HexaBit/Scene Object")]
    public class SceneObject : ScriptableObject {
        [field: SerializeField] public SceneData SceneData { get; private set; }

        public static implicit operator SceneData(SceneObject sceneObj) => sceneObj.SceneData;
        public static implicit operator string(SceneObject sceneObj) => sceneObj.SceneData;
    }
}