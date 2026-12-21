// CharacteristicSign.cs - a small numbered sign for one characteristic of your experience.
// Select a sign, type in the "What It Is" box in the Inspector, and the sign updates.
// Created by Isac Artzi

using UnityEngine;

[ExecuteAlways]   // so the text also changes while you are editing, not only in Play mode
[RequireComponent(typeof(TextMesh))]
public class CharacteristicSign : MonoBehaviour
{
    public int number = 1;

    [TextArea(1, 3)]
    public string whatItIs = "Type a characteristic";

    void OnEnable()   { Refresh(); }
    void OnValidate() { Refresh(); }

    public void Refresh()
    {
        TextMesh sign = GetComponent<TextMesh>();
        if (sign != null) sign.text = number + ". " + whatItIs;
    }
}
