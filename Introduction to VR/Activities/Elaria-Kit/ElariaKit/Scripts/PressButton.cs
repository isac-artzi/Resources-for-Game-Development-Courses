// PressButton.cs - a button in the world. Point at it and squeeze the grip.
// In the Inspector, the "On Press" list says what happens.
// Created by Isac Artzi

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRSimpleInteractable))]
public class PressButton : MonoBehaviour
{
    [Tooltip("What should happen when the player presses this button?")]
    public UnityEvent onPress = new UnityEvent();

    [Tooltip("Optional sound.")]
    public AudioClip sound;

    float lastPress = -10f;
    Vector3 normalSize;

    void Awake()
    {
        normalSize = transform.localScale;
        GetComponent<XRSimpleInteractable>().selectEntered.AddListener(OnSelected);
    }

    void OnSelected(SelectEnterEventArgs args)
    {
        if (args.interactorObject is XRSocketInteractor) return;   // a belt pocket is not a hand
        Buzz.Hand(args.interactorObject);
        Press();
    }

    public void Press()
    {
        if (Time.time - lastPress < 0.3f) return;   // ignore accidental double presses
        lastPress = Time.time;
        if (sound != null) AudioSource.PlayClipAtPoint(sound, transform.position);
        onPress.Invoke();
    }

    void Update()
    {
        // Shrinks a little when pressed, then grows back, so the player sees that it worked.
        bool justPressed = Time.time - lastPress < 0.15f;
        transform.localScale = justPressed ? normalSize * 0.85f : normalSize;
    }
}
