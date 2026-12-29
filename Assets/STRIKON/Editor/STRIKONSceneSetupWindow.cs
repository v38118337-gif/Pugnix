#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace STRIKON.Editor
{
    public sealed class STRIKONSceneSetupWindow : EditorWindow
    {
        private TextAsset poseModel;
        private bool addMediaPipeRunner = true;
        private const string ScenePath = "Assets/Scenes/STRIKONTraining.unity";

        [MenuItem("STRIKON/Setup Training Scene")]
        private static void Open()
        {
            GetWindow<STRIKONSceneSetupWindow>("STRIKON Setup");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("STRIKON — First Mobile Scene", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Creates a minimal training scene with camera lifecycle, stance selection, session controls and live camera preview.",
                MessageType.Info);

            addMediaPipeRunner = EditorGUILayout.Toggle("Add MediaPipe runner if installed", addMediaPipeRunner);
            poseModel = (TextAsset)EditorGUILayout.ObjectField(
                "Pose Landmarker .bytes model", poseModel, typeof(TextAsset), false);

            EditorGUILayout.Space();
            if (GUILayout.Button("Create / Rebuild Training Scene", GUILayout.Height(34f)))
                BuildScene();
        }

        private void BuildScene()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scenes"))
                AssetDatabase.CreateFolder("Assets", "Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var app = new GameObject("STRIKON App");
            app.AddComponent<CameraPreviewController>();
            var session = app.AddComponent<TrainingSessionController>();
            app.AddComponent<STRIKONMobileUI>();

            if (addMediaPipeRunner)
                TryAddMediaPipe(app, session);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = app;
            EditorGUIUtility.PingObject(app);
            EditorUtility.DisplayDialog(
                "STRIKON scene created",
                "Training scene saved. Verify the MediaPipe runner and model in the Inspector before building.",
                "OK");
        }

        private void TryAddMediaPipe(GameObject app, TrainingSessionController session)
        {
            var runnerType = System.Type.GetType("STRIKON.MediaPipe.MediaPipePoseRunner, STRIKON.MediaPipe");
            var installerType = System.Type.GetType("STRIKON.MediaPipe.MediaPipePoseSourceInstaller, STRIKON.MediaPipe");

            if (runnerType == null || installerType == null)
            {
                Debug.LogWarning("STRIKON: MediaPipe assembly not found. Scene created without real pose inference.");
                return;
            }

            var runner = app.AddComponent(runnerType);
            if (poseModel != null)
            {
                var runnerObject = new SerializedObject(runner);
                runnerObject.FindProperty("modelAsset").objectReferenceValue = poseModel;
                runnerObject.ApplyModifiedPropertiesWithoutUndo();
            }
            else
            {
                Debug.LogWarning("STRIKON: assign the Pose Landmarker .bytes model to the runner before testing.");
            }

            var installer = app.AddComponent(installerType);
            var installerObject = new SerializedObject(installer);
            installerObject.FindProperty("session").objectReferenceValue = session;
            installerObject.FindProperty("runner").objectReferenceValue = runner;
            installerObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void AddSceneToBuildSettings(string path)
        {
            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            for (int i = 0; i < scenes.Count; i++)
            {
                if (scenes[i].path == path)
                {
                    scenes[i] = new EditorBuildSettingsScene(path, true);
                    EditorBuildSettings.scenes = scenes.ToArray();
                    return;
                }
            }

            scenes.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
#endif
