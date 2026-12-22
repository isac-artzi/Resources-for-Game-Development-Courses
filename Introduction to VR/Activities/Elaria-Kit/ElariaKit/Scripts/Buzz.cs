// Buzz.cs - makes a controller vibrate for a moment. Other scripts call Buzz.Hand(...).
// Created by Isac Artzi

using UnityEngine.XR.Interaction.Toolkit.Interactors;

public static class Buzz
{
    public static void Hand(IXRInteractor who, float strength = 0.5f, float seconds = 0.1f)
    {
        XRBaseInputInteractor hand = who as XRBaseInputInteractor;
        if (hand != null) hand.SendHapticImpulse(strength, seconds);
    }
}
