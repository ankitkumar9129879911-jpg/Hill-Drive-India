#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor-side checks for project structure. This is not a substitute for
// entering Play Mode or profiling on a physical Android device.
public static class HDIProjectValidator
{
    const string MainScene = "Assets/Scenes/Main.unity";

    [MenuItem("Hill Drive India/Validate Project")]
    public static void ValidateProject()
    {
        List<string> errors = new List<string>();
        List<string> warnings = new List<string>();

        string sceneFile = Path.Combine(Application.dataPath, "Scenes/Main.unity");
        if (!File.Exists(sceneFile))
            errors.Add("Main scene file is missing: " + MainScene);

        bool sceneEnabled = false;
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (scene.path == MainScene && scene.enabled)
            {
                sceneEnabled = true;
                break;
            }
        }
        if (!sceneEnabled)
            errors.Add("Main scene is not enabled in Build Settings.");

        MonoScript gameScript = AssetDatabase.LoadAssetAtPath<MonoScript>("Assets/Scripts/HillDriveGame.cs");
        if (gameScript == null || gameScript.GetClass() == null)
            errors.Add("HillDriveGame.cs is missing or has a compile/class-resolution error.");

        MonoScript vehicleFactory = AssetDatabase.LoadAssetAtPath<MonoScript>("Assets/Scripts/HDIProceduralVehicleFactory.cs");
        if (vehicleFactory == null || vehicleFactory.GetClass() == null)
            errors.Add("HDIProceduralVehicleFactory.cs is missing or has a compile/class-resolution error.");

        string androidId = PlayerSettings.GetApplicationIdentifier(BuildTargetGroup.Android);
        if (string.IsNullOrEmpty(androidId))
            errors.Add("Android application identifier is empty.");

        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
            warnings.Add("Android Build Support is not installed in this Unity Editor.");

        if (!Application.unityVersion.StartsWith("6000.3."))
            warnings.Add("Project is running on " + Application.unityVersion + "; the CI workflow is pinned to Unity 6000.3.30f1.");

        if (errors.Count == 0)
            Debug.Log("[Hill Drive India] Project structure validation PASSED.");
        else
            foreach (string error in errors) Debug.LogError("[Hill Drive India] " + error);

        foreach (string warning in warnings) Debug.LogWarning("[Hill Drive India] " + warning);

        Debug.Log("[Hill Drive India] Validation summary: " + errors.Count + " error(s), " +
                  warnings.Count + " warning(s). Open Assets/Scenes/Main.unity and press Play for runtime checks.");
    }

    [MenuItem("Hill Drive India/Open Main Scene")]
    public static void OpenMainScene()
    {
        if (!File.Exists(Path.Combine(Application.dataPath, "Scenes/Main.unity")))
        {
            Debug.LogError("[Hill Drive India] Main scene not found.");
            return;
        }

        EditorSceneManager.OpenScene(MainScene, OpenSceneMode.Single);
    }
}
#endif
