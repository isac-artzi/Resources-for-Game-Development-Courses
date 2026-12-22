// MoveSettings.cs - lets the player choose how to move.
// The buttons on the settings board call these functions.
// Created by Isac Artzi

using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

public class MoveSettings : MonoBehaviour
{
    public TextMesh display;

    [Tooltip("Walking speed in meters per second. A calm walk is about 1.5.")]
    public float speed = 1.5f;
    [Tooltip("How far one turn goes, in degrees.")]
    public float turnDegrees = 30f;

    bool canTeleport = true, canWalk = true;

    void Start() { Apply(); }

    public void TeleportOnly() { canTeleport = true;  canWalk = false; Apply(); }
    public void WalkOnly()     { canTeleport = false; canWalk = true;  Apply(); }
    public void Both()         { canTeleport = true;  canWalk = true;  Apply(); }
    public void Slower()       { speed = Mathf.Max(0.5f, speed - 0.5f); Apply(); }
    public void Faster()       { speed = Mathf.Min(4f, speed + 0.5f);   Apply(); }

    // Changes the turn between small, medium and large steps.
    public void ChangeTurn()
    {
        turnDegrees = turnDegrees < 40f ? 45f : turnDegrees < 60f ? 90f : 30f;
        Apply();
    }

    void Apply()
    {
        foreach (ContinuousMoveProvider walk in FindObjectsByType<ContinuousMoveProvider>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            walk.enabled = canWalk;
            walk.moveSpeed = speed;
        }
        // If the floor does not accept teleporting, the player cannot teleport.
        foreach (BaseTeleportationInteractable floor in FindObjectsByType<BaseTeleportationInteractable>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            floor.enabled = canTeleport;

        foreach (SnapTurnProvider turn in FindObjectsByType<SnapTurnProvider>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            turn.turnAmount = turnDegrees;

        if (display != null)
            display.text = "Moving: " + (canTeleport && canWalk ? "teleport + walk" : canTeleport ? "teleport only" : "walk only") +
                           "\nSpeed: " + speed.ToString("F1") + " m/s\nTurn: " + turnDegrees.ToString("F0") + " degrees";
    }
}
