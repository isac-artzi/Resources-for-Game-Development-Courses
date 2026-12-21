// GalleryStops.cs - desktop helper for the Mock View Gallery.
//   Press 1, 2 or 3 : jump to a stand
//   Press P         : save a picture of the Game window for your report
// Pictures go to a folder named "Screenshots" inside your project folder.
// You do not need to change this script.
// Created by Isac Artzi

using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

public class GalleryStops : MonoBehaviour
{
    [Tooltip("What to move: the object that holds the player and the camera.")]
    public Transform player;

    [Tooltip("Where to stand for each part of the assignment.")]
    public Transform[] stops;

    void Update()
    {
        Keyboard keys = Keyboard.current;
        if (keys == null) return;   // no keyboard: we are running in the headset

        if (keys.digit1Key.wasPressedThisFrame) GoTo(0);
        if (keys.digit2Key.wasPressedThisFrame) GoTo(1);
        if (keys.digit3Key.wasPressedThisFrame) GoTo(2);
        if (keys.pKey.wasPressedThisFrame) SavePicture();
    }

    public void GoTo(int index)
    {
        if (player == null || stops == null || index < 0 || index >= stops.Length || stops[index] == null) return;
        player.SetPositionAndRotation(stops[index].position, stops[index].rotation);
    }

    void SavePicture()
    {
#if UNITY_EDITOR
        string folder = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Screenshots");
        Directory.CreateDirectory(folder);
        string file = Path.Combine(folder, "MockView_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png");
        ScreenCapture.CaptureScreenshot(file);
        Debug.Log("Picture saved: " + file);
#endif
    }
}
