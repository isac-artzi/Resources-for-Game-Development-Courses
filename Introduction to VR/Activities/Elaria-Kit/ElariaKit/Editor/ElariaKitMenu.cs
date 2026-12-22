// ElariaKitMenu.cs - adds the "Elaria Kit" menu to the top of the Unity window.
// Each topic uses a few of the menu items. You do not need to change this script.
// Created by Isac Artzi

using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

public static class ElariaKitMenu
{
    const string ScenePath = "Assets/Scenes/ElariaGame.unity";
    const string MaterialFolder = "Assets/ElariaKit/Materials";
    const string SoundFolder = "Assets/ElariaKit/Sounds/";
    const float ZoneSize = 14f;

    static readonly Color Gray = new Color(0.55f, 0.55f, 0.6f);
    static readonly Color Blue = new Color(0.25f, 0.42f, 0.85f);
    static readonly Color Dark = new Color(0.12f, 0.14f, 0.22f);

    // ================================================================ TOPIC 2

    [MenuItem("Elaria Kit/Topic 2/Build Game Scene", priority = 1)]
    public static void BuildFromMenu()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (File.Exists(ScenePath) && !EditorUtility.DisplayDialog("Elaria Kit",
                "You already have an ElariaGame scene. Building it again erases your work in it.", "Erase and rebuild", "Keep my work")) return;
        BuildScene();
    }

    public static void BuildScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var oldCamera = GameObject.Find("Main Camera");
        if (oldCamera != null) Object.DestroyImmediate(oldCamera);

        GameObject player = MakePlayer();
        player.transform.position = new Vector3(0f, 0f, 1.5f);
        Transform body = MovablePart(player);

        MakeZone("Forest", 0, new Color(0.36f, 0.55f, 0.33f), new Color(0.62f, 0.76f, 0.66f), 0.02f);
        MakeZone("Mountain Pass", 1, new Color(0.72f, 0.75f, 0.80f), new Color(0.80f, 0.84f, 0.90f), 0.09f);
        MakeZone("Ruins", 2, new Color(0.62f, 0.54f, 0.42f), new Color(0.72f, 0.64f, 0.52f), 0.03f);

        // Walls around the world, and gates between the zones.
        var walls = new GameObject("Walls").transform;
        var stone = Mat("Stone", Gray);
        Shape(PrimitiveType.Cube, "West Wall", walls, new Vector3(-7.1f, 1.25f, 21f), new Vector3(0.2f, 2.5f, 42f), stone);
        Shape(PrimitiveType.Cube, "East Wall", walls, new Vector3(7.1f, 1.25f, 21f), new Vector3(0.2f, 2.5f, 42f), stone);
        Shape(PrimitiveType.Cube, "South Wall", walls, new Vector3(0f, 1.25f, -0.1f), new Vector3(14.4f, 2.5f, 0.2f), stone);
        Shape(PrimitiveType.Cube, "North Wall", walls, new Vector3(0f, 1.25f, 42.1f), new Vector3(14.4f, 2.5f, 0.2f), stone);
        MakeGate(walls, 14f, 3f, stone);
        MakeGate(walls, 28f, 3f, stone);
        MakeGate(walls, 38f, 1.6f, stone);   // the small room at the end of the ruins

        // The three artifact pieces.
        MakePiece("Artifact Piece 1", new Vector3(4f, 1.15f, 10f));
        MakePiece("Artifact Piece 2", new Vector3(-4f, 1.15f, 24f));
        MakePiece("Artifact Piece 3", new Vector3(0f, 1.15f, 40.5f));

        // The sign that counts, and the welcome board with one button.
        var quest = new GameObject("Quest Log").AddComponent<QuestLog>();
        quest.transform.position = new Vector3(2.2f, 1.9f, 4f);
        Board("Board", quest.transform, new Vector3(0f, 0f, 0.03f), new Vector3(1.3f, 0.3f, 0.03f));
        quest.sign = Words("Words", quest.transform, Vector3.zero, "Artifact pieces: 0 of 3", 0.02f);

        var welcome = new GameObject("Welcome Board");
        welcome.transform.position = new Vector3(0f, 1.5f, 3.6f);
        Board("Board", welcome.transform, new Vector3(0f, 0.15f, 0.03f), new Vector3(1.6f, 0.7f, 0.03f));
        Words("Words", welcome.transform, new Vector3(0f, 0.25f, 0f), "REALM OF LEGENDS\nFind the three pieces", 0.025f);
        var start = MakeButton("Start Button", welcome.transform, new Vector3(0f, -0.08f, -0.02f), "START", new Color(0.2f, 0.65f, 0.4f));
        UnityEventTools.AddBoolPersistentListener(start.onPress, welcome.SetActive, false);

        AddSpeedMeter();

        var helper = new GameObject("Desktop Player (laptop testing)").AddComponent<DesktopPlayer>();
        helper.body = body;

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = new Color(0.62f, 0.76f, 0.66f);
        RenderSettings.fogDensity = 0.02f;

        EnsureFolder("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, ScenePath);
        PutFirstInBuild(ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("Your game scene is ready: Assets/Scenes/ElariaGame. Press Play to walk through it.");
    }

    [MenuItem("Elaria Kit/Topic 2/Add Artifact Piece", priority = 2)]
    static void AddPiece() { Finish(MakePiece("Artifact Piece", SpotInView(1.15f))); }

    [MenuItem("Elaria Kit/Topic 2/Add Press Button", priority = 3)]
    static void AddButton() { Finish(MakeButton("Press Button", null, SpotInView(1.2f), "PRESS", Blue).gameObject); }

    [MenuItem("Elaria Kit/Topic 2/Add Speed Meter", priority = 4)]
    static void AddSpeedMeterMenu() { Finish(AddSpeedMeter()); }

    static GameObject AddSpeedMeter()
    {
        var meter = new GameObject("Speed Meter").AddComponent<SpeedMeter>();
        meter.transform.position = new Vector3(-2.2f, 1.9f, 4f);
        Board("Board", meter.transform, new Vector3(0f, 0f, 0.03f), new Vector3(1.1f, 0.4f, 0.03f));
        meter.display = Words("Words", meter.transform, Vector3.zero, "FPS", 0.02f);
        return meter.gameObject;
    }

    [MenuItem("Elaria Kit/Topic 2/Speed Test: Add 300 Balls", priority = 5)]
    static void AddBalls()
    {
        var parent = new GameObject("Speed Test Balls").transform;
        var material = Mat("Ball", new Color(0.9f, 0.5f, 0.3f));
        for (int i = 0; i < 300; i++)
            Shape(PrimitiveType.Sphere, "Ball", parent, new Vector3(Random.Range(-6f, 6f), Random.Range(0.3f, 3f), Random.Range(6f, 13f)), Vector3.one * 0.3f, material);
        Finish(parent.gameObject);
        Debug.Log("300 balls added in the forest. Delete 'Speed Test Balls' in the Hierarchy when you finish the test.");
    }

    // ================================================================ TOPIC 3

    [MenuItem("Elaria Kit/Topic 3/Measure Selected Object", priority = 20)]
    static void Measure()
    {
        if (!SomethingSelected()) return;
        Bounds b;
        if (!FindBounds(Selection.activeGameObject, out b)) { Tell("This object has nothing to measure. Select one that you can see."); return; }
        Tell(Selection.activeGameObject.name + " is " + b.size.y.ToString("F2") + " m high, " + b.size.x.ToString("F2") + " m wide and " + b.size.z.ToString("F2") + " m deep.");
    }

    [MenuItem("Elaria Kit/Topic 3/Scatter 10 Copies in This Zone", priority = 21)]
    static void Scatter()
    {
        if (!SomethingSelected()) return;
        GameObject original = Selection.activeGameObject;
        if (EditorUtility.IsPersistent(original)) { Tell("Drag the model into the scene first. Then select it in the Hierarchy."); return; }

        Zone zone = NearestZone(original.transform.position);
        if (zone == null) { Tell("There is no zone in this scene. Build the game scene first."); return; }

        var parent = new GameObject(original.name + " copies").transform;
        Undo.RegisterCreatedObjectUndo(parent.gameObject, "Scatter");
        for (int i = 0; i < 10; i++)
        {
            GameObject source = PrefabUtility.GetCorrespondingObjectFromSource(original);
            GameObject copy = source != null ? (GameObject)PrefabUtility.InstantiatePrefab(source) : Object.Instantiate(original);
            copy.name = original.name + " " + (i + 1);
            copy.transform.SetParent(parent, false);
            // Keep the path in the middle free: 2 meters or more to the left or right.
            float side = Random.value < 0.5f ? -1f : 1f;
            copy.transform.position = new Vector3(zone.transform.position.x + side * Random.Range(2f, zone.size.x / 2f - 0.8f),
                                                  original.transform.position.y,
                                                  zone.transform.position.z + Random.Range(-zone.size.y / 2f + 0.8f, zone.size.y / 2f - 0.8f));
            copy.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * original.transform.rotation;
            copy.transform.localScale = original.transform.localScale * Random.Range(0.8f, 1.2f);
        }
        Finish(parent.gameObject);
    }

    [MenuItem("Elaria Kit/Topic 3/Hide When Far Away (LOD)", priority = 22)]
    static void AddLod()
    {
        if (!SomethingSelected()) return;
        int done = 0;
        foreach (GameObject thing in Selection.gameObjects)
        {
            // A group of copies: treat every copy on its own.
            bool isGroup = thing.GetComponent<Renderer>() == null && thing.transform.childCount > 1 && thing.name.EndsWith("copies");
            if (isGroup) foreach (Transform child in thing.transform) done += LodFor(child.gameObject);
            else done += LodFor(thing);
        }
        Tell("Done for " + done + " objects. They disappear when they look very small on the screen.");
    }

    static int LodFor(GameObject thing)
    {
        if (thing.GetComponentInChildren<LODGroup>() != null) return 0;   // many downloaded models already have one
        Renderer[] parts = thing.GetComponentsInChildren<Renderer>();
        if (parts.Length == 0) return 0;
        LODGroup group = Undo.AddComponent<LODGroup>(thing);
        group.SetLODs(new[] { new LOD(0.05f, parts) });   // hidden below 5 percent of the screen height
        group.RecalculateBounds();
        return 1;
    }

    // ================================================================ TOPIC 4

    [MenuItem("Elaria Kit/Topic 4/Add Belt with 3 Pockets", priority = 40)]
    static void AddBelt()
    {
        var belt = new GameObject("Belt").AddComponent<Belt>();
        belt.transform.position = new Vector3(0f, 0.95f, 1.9f);
        for (int i = 0; i < 3; i++)
        {
            var pocket = new GameObject("Pocket " + (i + 1));
            pocket.transform.SetParent(belt.transform, false);
            pocket.transform.localPosition = new Vector3((i - 1) * 0.22f, 0f, 0f);
            var area = pocket.AddComponent<SphereCollider>();
            area.isTrigger = true;
            area.radius = 0.09f;
            pocket.AddComponent<XRSocketInteractor>();
            var plate = Shape(PrimitiveType.Cylinder, "Plate", pocket.transform, new Vector3(0f, -0.1f, 0f), new Vector3(0.16f, 0.01f, 0.16f), Mat("Pocket", Blue));
            Object.DestroyImmediate(plate.GetComponent<Collider>());
        }
        Finish(belt.gameObject);
    }

    [MenuItem("Elaria Kit/Topic 4/Add Guide", priority = 41)]
    static void AddGuide()
    {
        var guide = new GameObject("Guide").AddComponent<GuideTalk>();
        guide.transform.position = new Vector3(-2.5f, 0f, 6f);
        Shape(PrimitiveType.Capsule, "Body", guide.transform, new Vector3(0f, 0.85f, 0f), new Vector3(0.5f, 0.85f, 0.5f), Mat("Guide", new Color(1f, 0.85f, 0.45f)));

        var panel = new GameObject("Speech Panel");
        panel.transform.SetParent(guide.transform, false);
        panel.transform.localPosition = new Vector3(0.9f, 1.6f, 0f);
        Board("Board", panel.transform, new Vector3(0f, 0f, 0.03f), new Vector3(1.1f, 0.6f, 0.03f));
        guide.words = Words("Words", panel.transform, new Vector3(0f, 0.08f, 0f), "...", 0.018f);
        guide.panel = panel;
        var next = MakeButton("Next Button", panel.transform, new Vector3(0.35f, -0.2f, -0.02f), "NEXT", Blue);
        UnityEventTools.AddPersistentListener(next.onPress, guide.Next);
        Finish(guide.gameObject);
    }

    [MenuItem("Elaria Kit/Topic 4/Add Stone Puzzle and Door", priority = 42)]
    static void AddPuzzle()
    {
        var door = Shape(PrimitiveType.Cube, "Door", null, new Vector3(0f, 1.25f, 38f), new Vector3(1.6f, 2.5f, 0.15f), Mat("Door", new Color(0.42f, 0.33f, 0.25f)));
        var slide = door.AddComponent<SlidingDoor>();
        slide.moveBy = new Vector3(0f, -2.45f, 0f);
        Undo.RegisterCreatedObjectUndo(door, "Add Door");

        var puzzle = new GameObject("Stone Puzzle").AddComponent<StonePuzzle>();
        puzzle.transform.position = new Vector3(-3.5f, 0f, 36.5f);
        puzzle.stones = new Renderer[3];
        string[] marks = { "SUN", "MOON", "STAR" };
        for (int i = 0; i < 3; i++)
        {
            var stone = MakeButton("Stone " + marks[i], puzzle.transform, new Vector3((i - 1) * 0.6f, 1.1f, 0f), marks[i], Gray, 0.4f);
            puzzle.stones[i] = stone.GetComponent<Renderer>();
            UnityEventTools.AddIntPersistentListener(stone.onPress, puzzle.PressStone, i);
        }
        UnityEventTools.AddPersistentListener(puzzle.onSolved, slide.Open);
        Finish(puzzle.gameObject);
        Debug.Log("The right order is STAR, SUN, MOON. Give the player a hint somewhere in your world.");
    }

    // ================================================================ TOPIC 5

    [MenuItem("Elaria Kit/Topic 5/Add Movement Settings Board", priority = 60)]
    static void AddMoveSettings()
    {
        var board = new GameObject("Movement Settings").AddComponent<MoveSettings>();
        board.transform.position = new Vector3(4.2f, 1.4f, 4f);
        Board("Board", board.transform, new Vector3(0f, 0f, 0.03f), new Vector3(1.7f, 1.1f, 0.03f));
        board.display = Words("Words", board.transform, new Vector3(0f, 0.34f, 0f), "Movement", 0.018f);
        var green = new Color(0.2f, 0.6f, 0.45f);
        SettingButton(board, "TELEPORT", -0.52f, 0.02f, green, board.TeleportOnly);
        SettingButton(board, "WALK", 0f, 0.02f, green, board.WalkOnly);
        SettingButton(board, "BOTH", 0.52f, 0.02f, green, board.Both);
        SettingButton(board, "SLOWER", -0.52f, -0.3f, Blue, board.Slower);
        SettingButton(board, "FASTER", 0f, -0.3f, Blue, board.Faster);
        SettingButton(board, "TURN", 0.52f, -0.3f, Blue, board.ChangeTurn);
        Finish(board.gameObject);
    }

    static void SettingButton(MoveSettings board, string label, float x, float y, Color color, UnityAction action)
    {
        var button = MakeButton(label + " Button", board.transform, new Vector3(x, y, -0.02f), label, color);
        UnityEventTools.AddPersistentListener(button.onPress, action);
    }

    // ================================================================ TOPIC 6

    [MenuItem("Elaria Kit/Topic 6/Add Zone Sounds and Music", priority = 80)]
    static void AddZoneSounds()
    {
        string[] files = { "forest", "wind", "cave" };
        Zone[] zones = Object.FindObjectsByType<Zone>(FindObjectsSortMode.None);
        System.Array.Sort(zones, (a, b) => a.transform.position.z.CompareTo(b.transform.position.z));
        for (int i = 0; i < zones.Length && i < files.Length; i++)
        {
            if (zones[i].zoneSound == null) zones[i].zoneSound = Undo.AddComponent<AudioSource>(zones[i].gameObject);
            AudioSource s = zones[i].zoneSound;
            s.clip = Sound(files[i]);
            s.loop = true;
            s.playOnAwake = false;
            s.spatialBlend = 0f;   // the sound of a whole place comes from everywhere
            EditorUtility.SetDirty(zones[i]);
        }
        if (GameObject.Find("Music") == null)
        {
            var music = new GameObject("Music").AddComponent<AudioSource>();
            music.clip = Sound("music");
            music.loop = true;
            music.volume = 0.2f;
            music.spatialBlend = 0f;
            Undo.RegisterCreatedObjectUndo(music.gameObject, "Add Music");
        }
        MarkChanged();
        Tell(zones.Length + " zones have a sound now, and there is quiet music. Press Play and walk from zone to zone.");
    }

    [MenuItem("Elaria Kit/Topic 6/Add Sound Effects", priority = 81)]
    static void AddEffects()
    {
        int count = 0;
        foreach (var x in Object.FindObjectsByType<ArtifactPiece>(FindObjectsSortMode.None)) { if (x.sound == null) { x.sound = Sound("pickup"); EditorUtility.SetDirty(x); count++; } }
        foreach (var x in Object.FindObjectsByType<PressButton>(FindObjectsInactive.Include, FindObjectsSortMode.None)) { if (x.sound == null) { x.sound = Sound("click"); EditorUtility.SetDirty(x); count++; } }
        foreach (var x in Object.FindObjectsByType<SlidingDoor>(FindObjectsSortMode.None)) { if (x.sound == null) { x.sound = Sound("door"); EditorUtility.SetDirty(x); count++; } }
        foreach (var x in Object.FindObjectsByType<FinishPlace>(FindObjectsSortMode.None)) { if (x.sound == null) { x.sound = Sound("chime"); EditorUtility.SetDirty(x); count++; } }
        MarkChanged();
        Tell(count + " objects have a sound now. Select one to change it in the Inspector.");
    }

    [MenuItem("Elaria Kit/Topic 6/Add Sound Source", priority = 82)]
    static void AddSource()
    {
        Finish(MakeSource("Sound Source", SpotInView(1.2f), "beacon", 1f, true).gameObject);
    }

    [MenuItem("Elaria Kit/Topic 6/Add Dark Mode", priority = 83)]
    static void AddDark()
    {
        var dark = new GameObject("Dark Mode").AddComponent<DarkMode>();
        dark.beacons = new[]
        {
            MakeSource("Beacon 1", new Vector3(-4f, 1.2f, 31f), "beacon", 1f, false),
            MakeSource("Beacon 2", new Vector3(3.5f, 1.2f, 33.5f), "beacon", 1.25f, false),
            MakeSource("Beacon 3 (goal)", new Vector3(-1f, 1.2f, 36f), "chime", 1f, false)
        };
        foreach (AudioSource b in dark.beacons) b.transform.SetParent(dark.transform, true);
        var button = MakeButton("Dark Button", dark.transform, new Vector3(2f, 1.3f, 29.5f), "DARK", Dark);
        UnityEventTools.AddPersistentListener(button.onPress, dark.Toggle);
        Finish(dark.gameObject);
    }

    static AudioSource MakeSource(string name, Vector3 position, string clip, float pitch, bool playOnAwake)
    {
        var ball = Shape(PrimitiveType.Sphere, name, null, position, Vector3.one * 0.2f, Mat("Sound", new Color(0.4f, 0.8f, 1f)));
        Object.DestroyImmediate(ball.GetComponent<Collider>());
        var s = ball.AddComponent<AudioSource>();
        s.clip = Sound(clip);
        s.loop = true;
        s.pitch = pitch;
        s.playOnAwake = playOnAwake;
        s.spatialBlend = 1f;    // 1 = the sound comes from this exact place
        s.minDistance = 1f;
        s.maxDistance = 12f;
        s.rolloffMode = AudioRolloffMode.Linear;
        s.dopplerLevel = 0f;
        return s;
    }

    static AudioClip Sound(string name)
    {
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(SoundFolder + name + ".wav");
        if (clip == null) Debug.LogWarning("Sound not found: " + SoundFolder + name + ".wav. Is the whole ElariaKit folder in Assets?");
        return clip;
    }

    // ================================================================ TOPIC 7

    [MenuItem("Elaria Kit/Topic 7/Add Altar and Ending", priority = 100)]
    static void AddEnding()
    {
        var altar = new GameObject("Altar").AddComponent<FinishPlace>();
        altar.transform.position = new Vector3(4.5f, 0f, 35f);
        Shape(PrimitiveType.Cylinder, "Stone", altar.transform, new Vector3(0f, 0.45f, 0f), new Vector3(0.8f, 0.45f, 0.8f), Mat("Stone", Gray));
        Board("Board", altar.transform, new Vector3(0f, 1.75f, 0.53f), new Vector3(1.6f, 0.6f, 0.03f));
        altar.sign = Words("Words", altar.transform, new Vector3(0f, 1.75f, 0.5f), "The altar waits.", 0.02f);
        altar.quest = Object.FindFirstObjectByType<QuestLog>();
        altar.sound = Sound("chime");
        var again = MakeButton("Play Again Button", altar.transform, new Vector3(0f, 1.3f, 0.45f), "PLAY AGAIN", Blue);
        UnityEventTools.AddPersistentListener(again.onPress, altar.Restart);
        Finish(altar.gameObject);
    }

    [MenuItem("Elaria Kit/Topic 7/Check My Game", priority = 101)]
    public static void CheckGame()
    {
        string report = "GAME CHECK\n";
        report += Line(Object.FindObjectsByType<Zone>(FindObjectsSortMode.None).Length >= 3, "three zones");
        report += Line(Object.FindObjectsByType<ArtifactPiece>(FindObjectsSortMode.None).Length >= 3, "three artifact pieces");
        report += Line(Object.FindFirstObjectByType<QuestLog>() != null, "a sign that counts the pieces");
        report += Line(Object.FindFirstObjectByType<GuideTalk>() != null, "a guide");
        report += Line(Object.FindFirstObjectByType<Belt>() != null, "an inventory (belt)");
        report += Line(Object.FindFirstObjectByType<StonePuzzle>() != null && Object.FindFirstObjectByType<SlidingDoor>() != null, "a puzzle and a door");
        report += Line(Object.FindFirstObjectByType<MoveSettings>() != null, "movement settings");
        bool sounds = false;
        foreach (Zone z in Object.FindObjectsByType<Zone>(FindObjectsSortMode.None)) sounds |= z.zoneSound != null;
        report += Line(sounds, "zone sounds");
        report += Line(Object.FindFirstObjectByType<DarkMode>() != null, "a dark mode");
        FinishPlace end = Object.FindFirstObjectByType<FinishPlace>();
        report += Line(end != null && end.quest != null, "an ending that knows the quest");
        report += Line(GameObject.Find("Speed Test Balls") == null, "no test balls left in the scene");
        Tell(report);
    }

    static string Line(bool ok, string what) { return (ok ? "OK        " : "MISSING   ") + what + "\n"; }

    // ================================================================ building blocks

    static void MakeZone(string name, int index, Color ground, Color fog, float fogAmount)
    {
        var zone = new GameObject("Zone " + (index + 1) + " " + name).AddComponent<Zone>();
        zone.transform.position = new Vector3(0f, 0f, ZoneSize * (index + 0.5f));
        zone.zoneName = name;
        zone.size = new Vector2(ZoneSize, ZoneSize);
        zone.fogColor = fog;
        zone.fogAmount = fogAmount;

        // A Unity plane is 10 m wide, so 1.4 makes it 14 m.
        var floor = Shape(PrimitiveType.Plane, "Floor", zone.transform, Vector3.zero, new Vector3(1.4f, 1f, 1.4f), Mat("Ground " + name, ground));
        var area = floor.AddComponent<TeleportationArea>();
        int layer = InteractionLayerMask.GetMask("Teleport");
        area.interactionLayers = layer != 0 ? layer : 1 << 31;   // the layer that Unity's teleport ray looks for
    }

    static void MakeGate(Transform parent, float z, float opening, Material material)
    {
        float side = (ZoneSize - opening) / 2f;
        float x = opening / 2f + side / 2f;
        Shape(PrimitiveType.Cube, "Gate Left", parent, new Vector3(-x, 1.25f, z), new Vector3(side, 2.5f, 0.2f), material);
        Shape(PrimitiveType.Cube, "Gate Right", parent, new Vector3(x, 1.25f, z), new Vector3(side, 2.5f, 0.2f), material);
    }

    static GameObject MakePiece(string name, Vector3 position)
    {
        var piece = Shape(PrimitiveType.Cube, name, null, position, new Vector3(0.12f, 0.12f, 0.12f), Mat("Artifact", new Color(0.3f, 0.85f, 0.95f)));
        piece.transform.rotation = Quaternion.Euler(45f, 0f, 35f);
        var body = piece.AddComponent<Rigidbody>();
        body.isKinematic = true;     // it stays where the player leaves it
        body.useGravity = false;
        var grab = piece.AddComponent<XRGrabInteractable>();
        grab.throwOnDetach = false;
        grab.useDynamicAttach = true;
        piece.AddComponent<ArtifactPiece>();
        return piece;
    }

    static PressButton MakeButton(string name, Transform parent, Vector3 position, string label, Color color, float width = 0.44f)
    {
        var button = Shape(PrimitiveType.Cube, name, parent, position, new Vector3(width, width > 0.4f ? 0.16f : 0.4f, 0.05f), Mat("Button " + ColorUtility.ToHtmlStringRGB(color), color));
        button.AddComponent<XRSimpleInteractable>();
        var press = button.AddComponent<PressButton>();
        // The label is a child of a stretched box, so we undo the stretch.
        var words = Words("Label", button.transform, new Vector3(0f, 0f, -0.55f), label, 0.017f);
        Vector3 s = button.transform.localScale;
        words.transform.localScale = new Vector3(1f / s.x, 1f / s.y, 1f / s.z);
        return press;
    }

    static void Board(string name, Transform parent, Vector3 position, Vector3 size)
    {
        var board = Shape(PrimitiveType.Cube, name, parent, position, size, Mat("Board", Dark));
        Object.DestroyImmediate(board.GetComponent<Collider>());   // so it never blocks a button
    }

    static TextMesh Words(string name, Transform parent, Vector3 position, string text, float size)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        var mesh = go.AddComponent<TextMesh>();
        mesh.text = text;
        mesh.fontSize = 64;
        mesh.characterSize = size;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.color = Color.white;
        return mesh;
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

    static GameObject MakePlayer()
    {
        foreach (string wanted in new[] { "Complete XR Origin Set Up Variant", "XR Origin (XR Rig)" })
            foreach (string guid in AssetDatabase.FindAssets(wanted + " t:Prefab"))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (Path.GetFileNameWithoutExtension(path) != wanted) continue;
                return (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path));
            }
        Debug.LogWarning("No VR player found. Use the project you made from Unity's VR template (Activity 1.2). A plain camera was added for now.");
        var player = new GameObject("XR Origin (missing)");
        var offset = new GameObject("Camera Offset");
        offset.transform.SetParent(player.transform, false);
        var cam = new GameObject("Main Camera") { tag = "MainCamera" };
        cam.transform.SetParent(offset.transform, false);
        cam.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        cam.AddComponent<Camera>();
        cam.AddComponent<AudioListener>();
        return player;
    }

    static Transform MovablePart(GameObject player)
    {
        // XR Origin > Camera Offset > Main Camera: the part that moves is two levels above the camera.
        var cam = player.GetComponentInChildren<Camera>(true);
        if (cam == null || cam.transform.parent == null || cam.transform.parent.parent == null) return player.transform;
        return cam.transform.parent.parent;
    }

    static Zone NearestZone(Vector3 position)
    {
        Zone best = null;
        foreach (Zone zone in Object.FindObjectsByType<Zone>(FindObjectsSortMode.None))
            if (best == null || Vector3.Distance(position, zone.transform.position) < Vector3.Distance(position, best.transform.position)) best = zone;
        return best;
    }

    static bool FindBounds(GameObject thing, out Bounds bounds)
    {
        var parts = thing.GetComponentsInChildren<Renderer>();
        bounds = parts.Length > 0 ? parts[0].bounds : new Bounds();
        foreach (Renderer part in parts) bounds.Encapsulate(part.bounds);
        return parts.Length > 0;
    }

    static bool SomethingSelected()
    {
        if (Selection.activeGameObject != null) return true;
        Tell("First click an object in the Hierarchy.");
        return false;
    }

    static void Tell(string message)
    {
        Debug.Log(message);
        if (!Application.isBatchMode) EditorUtility.DisplayDialog("Elaria Kit", message, "OK");
    }

    static Vector3 SpotInView(float height)
    {
        Vector3 p = SceneView.lastActiveSceneView != null ? SceneView.lastActiveSceneView.pivot : new Vector3(0f, 0f, 5f);
        return new Vector3(p.x, height, p.z);
    }

    /// Selects a new object and lets Ctrl/Cmd+Z undo it.
    static void Finish(GameObject thing)
    {
        Undo.RegisterCreatedObjectUndo(thing, "Add " + thing.name);
        Selection.activeGameObject = thing;
        MarkChanged();
    }

    static void MarkChanged() { EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene()); }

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

    static void PutFirstInBuild(string path)
    {
        var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        list.RemoveAll(s => s.path == path);
        list.Insert(0, new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = list.ToArray();
    }
}
