// DesktopPlayer.cs - lets you test on a laptop without a headset.
//   W A S D ............ walk
//   Right mouse button .. hold and move to look around
//   Left click .......... press a button, or pick up an artifact piece in the middle of the view
// It turns itself off when a headset is connected, and it is never active in the app on the Quest.
// Created by Isac Artzi

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR;

public class DesktopPlayer : MonoBehaviour
{
    [Tooltip("The part of the player that moves (XR Origin).")]
    public Transform body;
    public float walkSpeed = 2f;
    public float reach = 4f;

    Transform head;
    float lookUpDown;
    bool ready;

    void Start()
    {
        if (!Application.isEditor || XRSettings.isDeviceActive || body == null || Player.Head == null)
        {
            enabled = false;
            return;
        }
        head = Player.Head;
        // Without a headset nothing moves the camera, so we place it at eye height ourselves.
        TrackedPoseDriver tracking = head.GetComponent<TrackedPoseDriver>();
        if (tracking != null) tracking.enabled = false;
        ready = true;
    }

    void Update()
    {
        if (!ready || Keyboard.current == null || Mouse.current == null) return;

        head.position = body.position + Vector3.up * 1.6f;

        if (Mouse.current.rightButton.isPressed)
        {
            Vector2 move = Mouse.current.delta.ReadValue() * 0.15f;
            body.Rotate(0f, move.x, 0f);
            lookUpDown = Mathf.Clamp(lookUpDown - move.y, -80f, 80f);
        }
        head.localRotation = Quaternion.Euler(lookUpDown, 0f, 0f);

        Keyboard k = Keyboard.current;
        float side = (k.dKey.isPressed ? 1f : 0f) - (k.aKey.isPressed ? 1f : 0f);
        float ahead = (k.wKey.isPressed ? 1f : 0f) - (k.sKey.isPressed ? 1f : 0f);
        Vector3 step = (body.right * side + body.forward * ahead) * walkSpeed * Time.deltaTime;
        CharacterController mover = body.GetComponent<CharacterController>();
        if (mover != null && mover.enabled) mover.Move(step);
        else body.position += step;

        if (Mouse.current.leftButton.wasPressedThisFrame) Click();
    }

    void Click()
    {
        // Look through everything in front of us and use the first thing that can be used.
        RaycastHit[] hits = Physics.RaycastAll(head.position, head.forward, reach);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        foreach (RaycastHit hit in hits)
        {
            PressButton button = hit.collider.GetComponentInParent<PressButton>();
            if (button != null) { button.Press(); return; }
            ArtifactPiece piece = hit.collider.GetComponentInParent<ArtifactPiece>();
            if (piece != null) { piece.PickUp(); return; }
        }
    }
}
