// Spinner.cs - turns an object around, like a collectible in a game.
// Put it on any object. No Rigidbody needed.
// Created by Isac Artzi

using UnityEngine;

public class Spinner : MonoBehaviour
{
    // Degrees turned each second. 360 is one full turn per second.
    public float degreesPerSecond = 90f;

    void Update()
    {
        // Time.deltaTime is the time since the last frame.
        // Multiplying by it gives the same speed on a fast laptop and in the headset.
        transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f);
    }
}
