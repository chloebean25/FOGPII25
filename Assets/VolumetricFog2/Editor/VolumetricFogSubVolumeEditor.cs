using UnityEngine;
using UnityEditor;
using UnityEditor.IMGUI.Controls;

namespace VolumetricFogAndMist2 {

    [CustomEditor(typeof(VolumetricFogSubVolume))]
    public class VolumetricFogSubVolumeEditor : Editor {

        const int PROFILE_BOX_PADDING = 5;
        const string PLAY_MODE_NOTE = "These settings are used in Play mode, when the camera enters this sub volume and the fog volume has Enable Sub Volumes turned on.";

        SerializedProperty profile, fadeDistance;
        VolumetricFogProfile cachedProfile;
        Editor cachedProfileEditor;
        GUIStyle boxStyle;

        private void OnEnable() {
            profile = serializedObject.FindProperty("profile");
            fadeDistance = serializedObject.FindProperty("fadeDistance");
        }

        private void OnDisable() {
            DestroyProfileEditor();
        }


        public override void OnInspectorGUI() {

            if (boxStyle == null) {
                boxStyle = new GUIStyle(GUI.skin.box);
                boxStyle.padding = new RectOffset(PROFILE_BOX_PADDING, PROFILE_BOX_PADDING, PROFILE_BOX_PADDING, PROFILE_BOX_PADDING);
            }

            EditorGUI.BeginChangeCheck();

            serializedObject.Update();

            EditorGUILayout.PropertyField(profile);
            EditorGUILayout.PropertyField(fadeDistance);

            serializedObject.ApplyModifiedProperties();

            if (profile.objectReferenceValue != null) {
                if (cachedProfile != profile.objectReferenceValue) {
                    DestroyProfileEditor();
                    cachedProfile = (VolumetricFogProfile)profile.objectReferenceValue;
                    cachedProfileEditor = CreateEditor(cachedProfile);
                }
                if (!Application.isPlaying) {
                    EditorGUILayout.HelpBox(PLAY_MODE_NOTE, MessageType.Info);
                }
                EditorGUILayout.BeginVertical(boxStyle);
                cachedProfileEditor.OnInspectorGUI();
                EditorGUILayout.EndVertical();
            } else {
                DestroyProfileEditor();
            }

            if (EditorGUI.EndChangeCheck() && Application.isPlaying) {
                RefreshFogVolumes();
            }

        }


        void DestroyProfileEditor() {
            if (cachedProfileEditor != null) {
                DestroyImmediate(cachedProfileEditor);
                cachedProfileEditor = null;
            }
            cachedProfile = null;
        }


        static void RefreshFogVolumes() {
            int fogCount = VolumetricFog.volumetricFogs.Count;
            for (int k = 0; k < fogCount; k++) {
                VolumetricFog fog = VolumetricFog.volumetricFogs[k];
                if (fog != null && fog.enableSubVolumes) {
                    fog.UpdateMaterialProperties();
                }
            }
        }


        private readonly BoxBoundsHandle m_BoundsHandle = new BoxBoundsHandle();

        protected virtual void OnSceneGUI() {
            VolumetricFogSubVolume vl = (VolumetricFogSubVolume)target;

            Bounds bounds = vl.GetBounds();
            m_BoundsHandle.center = bounds.center;
            m_BoundsHandle.size = bounds.size;

            // draw the handle
            EditorGUI.BeginChangeCheck();
            m_BoundsHandle.DrawHandle();
            if (EditorGUI.EndChangeCheck()) {
                // record the target object before setting new values so changes can be undone/redone
                Undo.RecordObject(vl, "Change Bounds");

                // copy the handle's updated data back to the target object
                Bounds newBounds = new Bounds();
                newBounds.center = m_BoundsHandle.center;
                newBounds.size = m_BoundsHandle.size;
                vl.SetBounds(newBounds);
            }
        }
    }

}