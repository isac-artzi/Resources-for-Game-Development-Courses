// StonePuzzle.cs - the player must press the stones in the right order.
// Right order: the door opens. Wrong stone: start again.
// Created by Isac Artzi

using UnityEngine;
using UnityEngine.Events;

public class StonePuzzle : MonoBehaviour
{
    [Tooltip("The right order. 0 is the first stone, 1 the second, 2 the third.")]
    public int[] rightOrder = { 2, 0, 1 };

    [Tooltip("The stones, from left to right.")]
    public Renderer[] stones;

    public Color normalColor = new Color(0.55f, 0.55f, 0.6f);
    public Color rightColor = new Color(0.3f, 0.85f, 0.5f);
    public Color wrongColor = new Color(0.9f, 0.3f, 0.3f);

    [Tooltip("What should happen when the puzzle is solved?")]
    public UnityEvent onSolved = new UnityEvent();

    int step;
    bool solved;

    void Start() { PaintAll(normalColor); }

    // Each stone has a Press Button that calls this with its own number.
    public void PressStone(int number)
    {
        if (solved || step >= rightOrder.Length) return;

        CancelInvoke();   // stop waiting to repaint after an earlier mistake
        if (step == 0) PaintAll(normalColor);

        if (number == rightOrder[step])
        {
            Paint(number, rightColor);
            step++;
            if (step == rightOrder.Length)
            {
                solved = true;
                onSolved.Invoke();
            }
        }
        else
        {
            step = 0;
            PaintAll(wrongColor);
            Invoke(nameof(BackToNormal), 0.8f);
        }
    }

    void BackToNormal() { PaintAll(normalColor); }

    void PaintAll(Color color)
    {
        for (int i = 0; i < stones.Length; i++) Paint(i, color);
    }

    void Paint(int number, Color color)
    {
        if (number >= 0 && number < stones.Length && stones[number] != null) stones[number].material.color = color;
    }
}
