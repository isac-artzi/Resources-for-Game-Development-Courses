// Bouncer.cs - makes an object jump when you press the Space bar.
// Put it on an object that has a Rigidbody (the Cube).
// Created by Isac Artzi

using UnityEngine;
using UnityEngine.InputSystem;   // Unity 6 reads the keyboard through the Input System

[RequireComponent(typeof(Rigidbody))]   // Unity adds a Rigidbody for you if one is missing
public class Bouncer : MonoBehaviour
{
    // This number appears in the Inspector. Try 3, 5 and 10.
    public float jumpForce = 5f;

    Rigidbody body;

    void Start()
    {
        body = GetComponent<Rigidbody>();   // remember our Rigidbody once, at the start
    }

    void Update()
    {
        // Was the Space bar pressed during this frame?
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            body.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);   // one quick push upward
        }
    }
}
