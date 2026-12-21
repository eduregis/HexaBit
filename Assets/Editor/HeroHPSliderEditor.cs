using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

namespace HexaBit.Core.Editor {
    [CustomEditor(typeof(HeroHPSlider))]
    public class HeroHPSliderEditor : SliderEditor {
        public override void OnInspectorGUI() {
            base.OnInspectorGUI(); // Draw the original Slider Inspector content first

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("HP Colors", EditorStyles.boldLabel);

            serializedObject.Update();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("colorGreen"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("colorYellow"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("colorRed"));

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Shield Bar", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("shieldSlider"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("shieldColor"));

            serializedObject.ApplyModifiedProperties();
        }
    }
}