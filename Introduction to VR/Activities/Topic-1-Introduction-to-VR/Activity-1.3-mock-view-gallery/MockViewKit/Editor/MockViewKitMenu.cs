// MockViewKitMenu.cs - adds a "Mock View Kit" menu to the top of the Unity window.
//   Build Gallery Scene : makes a new scene with three stands, one per part of the assignment
//   Add ...             : drops a life-size shape in front of you
// You do not need to change this script.
// Created by Isac Artzi

using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class MockViewKitMenu
{
    const string SceneFolder = "Assets/Scenes";
    const string ScenePath = "Assets/Scenes/MockViewGallery.unity";
    const string MaterialFolder = "Assets/MockViewKit/Materials";

    // ---------------------------------------------------------------- menu

    [MenuItem("Mock View Kit/Build Gallery Scene", priority = 0)]
    public static void BuildGalleryFromMenu()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (File.Exists(ScenePath) &&
            !EditorUtility.DisplayDialog("Mock View Kit",
                "You already have a MockViewGallery scene. Building it again erases your work in it.",
                "Erase and rebuild", "Keep my work"))
            return;
        BuildGallery();
    }

    [MenuItem("Mock View Kit/Add Person (1.7 m)", priority = 20)]
    static void AddPerson() { Drop(MakePerson(null, Vector3.zero)); }

    [MenuItem("Mock View Kit/Add Table (0.75 m high)", priority = 21)]
    static void AddTable()
    {
        var root = new GameObject("Table");
        var wood = Mat("Wood", new Color(0.55f, 0.38f, 0.22f));
        Shape(PrimitiveType.Cube, "Top", root.transform, new Vector3(0f, 0.725f, 0f), new Vector3(1.2f, 0.05f, 0.7f), wood);
        for (int i = 0; i < 4; i++)
        {
            float x = i % 2 == 0 ? -0.55f : 0.55f, z = i < 2 ? -0.3f : 0.3f;
            Shape(PrimitiveType.Cube, "Leg", root.transform, new Vector3(x, 0.35f, z), new Vector3(0.05f, 0.7f, 0.05f), wood);
        }
        Drop(root);
    }

    [MenuItem("Mock View Kit/Add Doorway (2.1 m)", priority = 22)]
    static void AddDoorway()
    {
        var root = new GameObject("Doorway");
        var stone = Mat("Stone", new Color(0.62f, 0.62f, 0.66f));
        Shape(PrimitiveType.Cube, "Left", root.transform, new Vector3(-0.5f, 1.05f, 0f), new Vector3(0.1f, 2.1f, 0.15f), stone);
        Shape(PrimitiveType.Cube, "Right", root.transform, new Vector3(0.5f, 1.05f, 0f), new Vector3(0.1f, 2.1f, 0.15f), stone);
        Shape(PrimitiveType.Cube, "Top", root.transform, new Vector3(0f, 2.15f, 0f), new Vector3(1.1f, 0.1f, 0.15f), stone);
        Drop(root);
    }

    [MenuItem("Mock View Kit/Add Tree (3 m)", priority = 23)]
    static void AddTree()
    {
        var root = new GameObject("Tree");
        Shape(PrimitiveType.Cylinder, "Trunk", root.transform, new Vector3(0f, 0.75f, 0f), new Vector3(0.25f, 0.75f, 0.25f), Mat("Wood", new Color(0.55f, 0.38f, 0.22f)));
        Shape(PrimitiveType.Sphere, "Leaves", root.transform, new Vector3(0f, 2.2f, 0f), Vector3.one * 1.6f, Mat("Leaves", new Color(0.24f, 0.52f, 0.28f)));
        Drop(root);
    }

    [MenuItem("Mock View Kit/Add Panel (screen or sign)", priority = 24)]
    static void AddPanel()
    {
        var root = new GameObject("Panel");
        Shape(PrimitiveType.Cube, "Board", root.transform, new Vector3(0f, 1.5f, 0f), new Vector3(1.2f, 0.7f, 0.03f), Mat("Panel", new Color(0.16f, 0.24f, 0.5f)));
        Drop(root);
    }

    // ---------------------------------------------------------------- gallery

    public static void BuildGallery()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var defaultCamera = GameObject.Find("Main Camera");
        if (defaultCamera != null) Object.DestroyImmediate(defaultCamera);   // the VR player brings its own

        Shape(PrimitiveType.Plane, "Floor", null, Vector3.zero, new Vector3(4f, 1f, 2f), Mat("Floor", new Color(0.80f, 0.82f, 0.86f)));

        GameObject player = MakePlayer();

        string[] titles = { "PART 1: LIFE EXPERIENCE", "PART 2: SOFTWARE APP", "PART 3: GAME" };
        Color[] colors = { new Color(0.24f, 0.62f, 0.45f), new Color(0.23f, 0.40f, 0.80f), new Color(0.62f, 0.32f, 0.70f) };
        var stops = new Transform[3];

        for (int i = 0; i < 3; i++)
        {
            float x = (i - 1) * 9f;   // the three stands are 9 m apart
            var stand = new GameObject("Stand " + (i + 1)).transform;
            stand.position = new Vector3(x, 0f, 0f);

            var color = Mat("Stand" + (i + 1), colors[i]);
            Shape(PrimitiveType.Cube, "Platform", stand, new Vector3(0f, 0.05f, 0f), new Vector3(6f, 0.1f, 4f), color);
            Shape(PrimitiveType.Cube, "Back Wall", stand, new Vector3(0f, 1.5f, 2f), new Vector3(6f, 3f, 0.1f), Mat("Wall", new Color(0.93f, 0.93f, 0.95f)));
            Label("Title", stand, new Vector3(0f, 2.7f, 1.9f), titles[i], 0.05f, new Color(0.12f, 0.14f, 0.2f));

            // Rulers: leave these in until your real objects are in place.
            Shape(PrimitiveType.Cube, "Ruler Cube (1 m)", stand, new Vector3(-2.3f, 0.6f, 1.2f), Vector3.one, Mat("Ruler", new Color(0.95f, 0.70f, 0.20f)));
            MakePerson(stand, new Vector3(2.4f, 0.1f, 1.2f));

            // Five small signs, one per characteristic.
            for (int n = 0; n < 5; n++)
            {
                var sign = Label("Characteristic " + (n + 1), stand, new Vector3(0f, 2.3f - n * 0.25f, 1.9f), "", 0.028f, new Color(0.2f, 0.23f, 0.33f));
                var text = sign.AddComponent<CharacteristicSign>();
                text.number = n + 1;
                text.Refresh();
            }

            var stop = new GameObject("Stop " + (i + 1)).transform;
            stop.SetParent(stand, false);
            stop.localPosition = new Vector3(0f, 0f, -3.5f);   // stand here and look at the wall
            stops[i] = stop;
        }

        var helper = new GameObject("Gallery Helper").AddComponent<GalleryStops>();
        helper.player = MovablePart(player);
        helper.stops = stops;
        helper.GoTo(0);

        EnsureFolder(SceneFolder);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AddToBuild(ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("Mock View Gallery is ready. Press Play, then press 1, 2 or 3 to visit each stand.");
    }

    /// Uses the player from Unity's VR project if there is one. Otherwise adds a plain camera at eye height.
    static GameObject MakePlayer()
    {
        string[] names = { "Complete XR Origin Set Up Variant", "XR Origin (XR Rig)" };
        foreach (string wanted in names)
        {
            foreach (string guid in AssetDatabase.FindAssets(wanted + " t:Prefab"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (Path.GetFileNameWithoutExtension(path) != wanted) continue;
                return (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path));
            }
        }
        Debug.LogWarning("This project has no VR player, so a plain camera was added. " +
                         "To see the gallery in a headset, use the project you made from Unity's VR template.");
        var player = new GameObject("Desktop Player");
        var cam = new GameObject("Main Camera") { tag = "MainCamera" };
        cam.transform.SetParent(player.transform, false);
        cam.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        cam.AddComponent<Camera>();
        cam.AddComponent<AudioListener>();
        return player;
    }

    /// In a VR rig the part to move is two levels above the camera (XR Origin > Camera Offset > Main Camera).
    static Transform MovablePart(GameObject player)
    {
        var cam = player.GetComponentInChildren<Camera>(true);
        if (cam == null || cam.transform.parent == null || cam.transform.parent.parent == null) return player.transform;
        return cam.transform.parent.parent;
    }

    // ---------------------------------------------------------------- small helpers

    static GameObject MakePerson(Transform parent, Vector3 position)
    {
        // A Unity capsule is 2 m tall, so 0.85 makes it 1.7 m.
        var person = new GameObject("Person (1.7 m)");
        person.transform.SetParent(parent, false);
        person.transform.localPosition = position;
        Shape(PrimitiveType.Capsule, "Body", person.transform, new Vector3(0f, 0.85f, 0f), new Vector3(0.45f, 0.85f, 0.45f), Mat("Person", new Color(0.85f, 0.55f, 0.45f)));
        return person;
    }

    static GameObject Shape(PrimitiveType type, string name, Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        var shape = GameObject.CreatePrimitive(type);
        shape.name = name;
        shape.transform.SetParent(parent, false);
        shape.transform.localPosition = position;
        shape.transform.localScale = scale;
        shape.GetComponent<Renderer>().sharedMaterial = material;
        return shape;
    }

    static GameObject Label(string name, Transform parent, Vector3 position, string words, float size, Color color)
    {
        var label = new GameObject(name);
        label.transform.SetParent(parent, false);
        label.transform.localPosition = position;
        var mesh = label.AddComponent<TextMesh>();
        mesh.text = words;
        mesh.fontSize = 64;
        mesh.characterSize = size;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.color = color;
        return label;
    }

    /// Places a new object on the floor in the middle of the Scene view, selects it, and lets Ctrl/Cmd+Z undo it.
    static void Drop(GameObject thing)
    {
        if (SceneView.lastActiveSceneView != null)
        {
            Vector3 p = SceneView.lastActiveSceneView.pivot;
            thing.transform.position = new Vector3(p.x, 0.1f, p.z);
        }
        Undo.RegisterCreatedObjectUndo(thing, "Add " + thing.name);
        Selection.activeGameObject = thing;
        EditorSceneManager.MarkSceneDirty(thing.scene);
    }

    static Material Mat(string name, Color color)
    {
        EnsureFolder(MaterialFolder);
        string path = MaterialFolder + "/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material != null) return material;   // keep any color you changed
        Shader shader = GraphicsSettings.currentRenderPipeline != null ? Shader.Find("Universal Render Pipeline/Lit") : null;
        material = new Material(shader != null ? shader : Shader.Find("Standard")) { color = color };
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }

    static void AddToBuild(string path)
    {
        // Put the gallery first so Build And Run opens it in the headset.
        var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        list.RemoveAll(s => s.path == path);
        list.Insert(0, new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = list.ToArray();
    }
}
