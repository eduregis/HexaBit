using System;

namespace HexaBit.Core {
    [Serializable]
    public class SceneData {
        public SceneField Scene;

        public static implicit operator string(SceneData data) => data?.Scene;
    }
}