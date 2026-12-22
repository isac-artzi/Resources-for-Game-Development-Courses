// QuestLog.cs - counts the artifact pieces and shows the number on a sign.
// Created by Isac Artzi

using UnityEngine;
using UnityEngine.Events;

public class QuestLog : MonoBehaviour
{
    public int piecesNeeded = 3;
    public TextMesh sign;

    [Tooltip("What should happen when the last piece is found?")]
    public UnityEvent onAllFound = new UnityEvent();

    public int PiecesFound { get; private set; }
    public bool Complete { get { return PiecesFound >= piecesNeeded; } }

    void Start() { ShowNumber(); }

    public void PieceFound()
    {
        PiecesFound++;
        ShowNumber();
        if (PiecesFound == piecesNeeded) onAllFound.Invoke();
    }

    void ShowNumber()
    {
        if (sign != null) sign.text = "Artifact pieces: " + PiecesFound + " of " + piecesNeeded;
    }
}
