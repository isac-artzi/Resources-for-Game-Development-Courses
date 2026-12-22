// DarkMode.cs - makes the world black, so the player must use sound.
// Call Toggle() from a button. On a laptop you can also press B.
// Created by Isac Artzi

using UnityEngine;
using UnityEngine.InputSystem;

public class DarkMode : MonoBehaviour
{
    [Tooltip("Sounds that show the way. They play only in the dark.")]
    public AudioSource[] beacons;

    [Tooltip("The dark ends when the player is this close to the last beacon (meters).")]
    public float arriveDistance = 1.2f;

    bool dark;
    int seeEverything;
    CameraClearFlags normalSky;
    Color normalColor;

    void Start() { SetBeacons(false); }

    public void Toggle()
    {
        Camera eyes = Camera.main;
        if (eyes == null) return;
        dark = !dark;

        if (dark)
        {
            seeEverything = eyes.cullingMask;   // remember the normal settings
            normalSky = eyes.clearFlags;
            normalColor = eyes.backgroundColor;
            eyes.cullingMask = 0;               // draw nothing. Sound is not affected.
            eyes.clearFlags = CameraClearFlags.SolidColor;
            eyes.backgroundColor = Color.black;
        }
        else
        {
            eyes.cullingMask = seeEverything;
            eyes.clearFlags = normalSky;
            eyes.backgroundColor = normalColor;
        }
        SetBeacons(dark);
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.bKey.wasPressedThisFrame) Toggle();

        // The lights come back when the player finds the last beacon.
        if (dark && beacons.Length > 0 && beacons[beacons.Length - 1] != null &&
            Player.DistanceTo(beacons[beacons.Length - 1].transform.position) < arriveDistance)
            Toggle();
    }

    void SetBeacons(bool on)
    {
        foreach (AudioSource beacon in beacons)
        {
            if (beacon == null) continue;
            if (on) beacon.Play(); else beacon.Stop();
        }
    }
}
