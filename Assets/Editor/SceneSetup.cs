using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SceneSetup
{
    [MenuItem("Tools/Setup Main Scene")]
    public static void CreateMainScene()
    {
        // Create a new scene with default objects
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Ensure Scenes folder exists
        System.IO.Directory.CreateDirectory("Assets/Scenes");

        // Try to add common manager components if their types are present
        AddManagerIfExists("GameManager");
        AddManagerIfExists("TimeManager");
        AddManagerIfExists("FarmManager");
        AddManagerIfExists("WeatherManager");
        AddManagerIfExists("EconomyManager");
        AddManagerIfExists("UIManager");

        // Save and open the scene
        string path = "Assets/Scenes/Main.unity";
        EditorSceneManager.SaveScene(scene, path);
        EditorSceneManager.OpenScene(path);

        Debug.Log("Main scene created at " + path + " and opened. Press Play to run the game in the Editor.");
    }

    private static void AddManagerIfExists(string typeName)
    {
        var assemblies = System.AppDomain.CurrentDomain.GetAssemblies();
        foreach (var asm in assemblies)
        {
            var type = asm.GetType(typeName);
            if (type == null)
            {
                // Try searching by name across all types in the assembly
                try
                {
                    foreach (var t in asm.GetTypes())
                    {
                        if (t.Name == typeName)
                        {
                            type = t;
                            break;
                        }
                    }
                }
                catch { }
            }

            if (type != null && typeof(MonoBehaviour).IsAssignableFrom(type))
            {
                var go = new GameObject(typeName);
                go.AddComponent(type);
                return;
            }
        }
    }
}
