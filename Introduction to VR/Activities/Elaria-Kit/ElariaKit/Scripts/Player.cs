// Player.cs - answers one question for the other scripts: where is the player's head?
// It is not on any object. Other scripts just ask Player.Position.
// Created by Isac Artzi

using UnityEngine;

public static class Player
{
    static Transform head;

    public static Transform Head
    {
        get
        {
            if (head == null && Camera.main != null) head = Camera.main.transform;
            return head;
        }
    }

    public static Vector3 Position
    {
        get { return Head != null ? Head.position : Vector3.zero; }
    }

    // Distance along the floor. Height does not count, so tall and short players are treated the same.
    public static float DistanceTo(Vector3 place)
    {
        Vector3 a = Position;
        a.y = 0f;
        place.y = 0f;
        return Vector3.Distance(a, place);
    }
}
