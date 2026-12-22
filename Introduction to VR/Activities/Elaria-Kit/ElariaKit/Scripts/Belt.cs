// Belt.cs - carries the inventory. It stays at the player's waist and turns slowly with the player.
// The three pockets are XR Socket Interactors: let go of an object near one and it stays there.
// Created by Isac Artzi

using UnityEngine;

public class Belt : MonoBehaviour
{
    [Tooltip("How far below the eyes (meters).")]
    public float belowEyes = 0.65f;
    [Tooltip("How far in front of the body (meters).")]
    public float inFront = 0.35f;
    public float turnSpeed = 4f;

    Vector3 facing = Vector3.forward;

    void LateUpdate()
    {
        if (Player.Head == null) return;

        // Follow the direction the player faces, but never tilt up or down with the head.
        Vector3 look = Player.Head.forward;
        look.y = 0f;
        if (look.sqrMagnitude > 0.05f)
            facing = Vector3.Slerp(facing, look.normalized, turnSpeed * Time.deltaTime);

        transform.position = Player.Position + Vector3.down * belowEyes + facing * inFront;
        transform.rotation = Quaternion.LookRotation(facing);
    }
}
