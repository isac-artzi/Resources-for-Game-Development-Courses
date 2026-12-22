// ArtifactPiece.cs - something the player collects. It floats and turns until it is picked up.
// Created by Isac Artzi

using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class ArtifactPiece : MonoBehaviour
{
    public float turnSpeed = 60f;      // degrees per second
    public float floatHeight = 0.05f;  // meters up and down

    [Tooltip("Optional sound when the player picks it up.")]
    public AudioClip sound;

    Vector3 home;
    bool found;

    void Awake()
    {
        home = transform.position;
        GetComponent<XRGrabInteractable>().selectEntered.AddListener(OnGrabbed);
    }

    void Update()
    {
        if (found) return;
        transform.Rotate(0f, turnSpeed * Time.deltaTime, 0f, Space.World);
        transform.position = home + Vector3.up * Mathf.Sin(Time.time * 2f) * floatHeight;
    }

    void OnGrabbed(SelectEnterEventArgs args)
    {
        if (args.interactorObject is UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor) return;
        Buzz.Hand(args.interactorObject);
        Found();
    }

    void Found()
    {
        if (found) return;   // count each piece only once
        found = true;
        if (sound != null) AudioSource.PlayClipAtPoint(sound, transform.position);
        QuestLog quest = FindFirstObjectByType<QuestLog>();
        if (quest != null) quest.PieceFound();
    }

    // Laptop testing only: a click collects the piece and hides it.
    public void PickUp()
    {
        Found();
        gameObject.SetActive(false);
    }
}
