using UnityEditor;
using UnityEngine;

namespace Baka.Audio.Editor
{
    [CustomEditor(typeof(AudioData), true)]
    public class AudioDataEditor : UnityEditor.Editor
    {
        [SerializeField] private AudioSource previewSource;

        private void OnEnable()
        {
            previewSource = EditorUtility
                .CreateGameObjectWithHideFlags("Audio Preview", HideFlags.HideAndDontSave, typeof(AudioSource))
                .GetComponent<AudioSource>();
        }

        private void OnDisable()
        {
            DestroyImmediate(previewSource.gameObject);
        }

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            
            if (GUILayout.Button("Preview"))
            {
                ((AudioData)target).PreviewAudio(previewSource);
            }
        }
    }
}
