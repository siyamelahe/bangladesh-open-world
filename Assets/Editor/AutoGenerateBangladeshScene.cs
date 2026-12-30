#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

[InitializeOnLoad]
public static class AutoGenerateBangladeshScene
{
    private const string ScenePath = "Assets/Scenes/BangladeshOpenWorld.unity";

    static AutoGenerateBangladeshScene()
    {
        EditorApplication.delayCall += EnsureSceneExists;
    }

    [MenuItem("Bangladesh Open World/Generate Prototype Scene")]
    public static void EnsureSceneExists()
    {
        if (File.Exists(ScenePath))
        {
            EnsureBuildSettings();
            return;
        }

        Directory.CreateDirectory("Assets/Scenes");
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject root = new GameObject("BangladeshWorldRoot");
        root.AddComponent&lt;BangladeshWorldBootstrap&gt;();
        EditorSceneManager.SaveScene(scene, ScenePath);
        EnsureBuildSettings();
        AssetDatabase.Refresh();
        Debug.Log("Generated Bangladesh Open World prototype scene at " + ScenePath);
    }

    private static void EnsureBuildSettings()
    {
        EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
        foreach (EditorBuildSettingsScene item in scenes)
            if (item.path == ScenePath &amp;&amp; item.enabled) return;
        var list = new System.Collections.Generic.List&lt;EditorBuildSettingsScene&gt;(scenes);
        list.RemoveAll(item =&gt; item.path == ScenePath);
        list.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = list.ToArray();
    }
}
#endif
