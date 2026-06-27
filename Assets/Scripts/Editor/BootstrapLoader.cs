#if UNITY_EDITOR

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class BootstrapLoader
{
    const string BootstrapScenePath =
        "Assets/Scenes/BootstrapScene.unity";

    const string PreviousSceneKey =
        "BOOTSTRAP_PREVIOUS_SCENE";

    static BootstrapLoader()
    {
        EditorApplication.playModeStateChanged +=
            OnPlayModeChanged;
    }

    static void OnPlayModeChanged(
        PlayModeStateChange state
    )
    {
        switch (state)
        {
            case PlayModeStateChange.ExitingEditMode:
                OnBeforeEnterPlayMode();
                break;

            case PlayModeStateChange.EnteredEditMode:
                OnReturnedToEditMode();
                break;
        }
    }

    static void OnBeforeEnterPlayMode()
    {
        string currentScene =
            EditorSceneManager
                .GetActiveScene()
                .path;

        if (currentScene == BootstrapScenePath)
            return;

        EditorPrefs.SetString(
            PreviousSceneKey,
            currentScene
        );

        EditorSceneManager
            .SaveCurrentModifiedScenesIfUserWantsTo();

        EditorSceneManager.OpenScene(
            BootstrapScenePath
        );
    }

    static void OnReturnedToEditMode()
    {
        if (!EditorPrefs.HasKey(
            PreviousSceneKey))
            return;

        string previousScene =
            EditorPrefs.GetString(
                PreviousSceneKey
            );

        if (string.IsNullOrEmpty(
            previousScene))
            return;

        EditorSceneManager.OpenScene(
            previousScene
        );
    }
}

#endif