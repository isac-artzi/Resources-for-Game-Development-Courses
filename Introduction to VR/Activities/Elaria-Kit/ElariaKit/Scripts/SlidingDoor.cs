// SlidingDoor.cs - a door that moves when another script calls Open().
// Created by Isac Artzi

using UnityEngine;

public class SlidingDoor : MonoBehaviour
{
    [Tooltip("How far the door moves when it opens (meters).")]
    public Vector3 moveBy = new Vector3(0f, -2.4f, 0f);
    public float seconds = 2f;

    [Tooltip("Optional sound.")]
    public AudioClip sound;

    Vector3 closed;
    float amount;     // 0 = closed, 1 = open
    bool opening;

    void Awake() { closed = transform.localPosition; }

    public void Open()
    {
        if (opening) return;
        opening = true;
        if (sound != null) AudioSource.PlayClipAtPoint(sound, transform.position);
    }

    public void Close() { opening = false; }

    void Update()
    {
        amount = Mathf.MoveTowards(amount, opening ? 1f : 0f, Time.deltaTime / Mathf.Max(0.1f, seconds));
        // SmoothStep starts slowly and ends slowly, like a heavy door.
        transform.localPosition = closed + moveBy * Mathf.SmoothStep(0f, 1f, amount);
    }
}
