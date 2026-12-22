// Zone.cs - one part of the world: forest, mountain pass or ruins.
// When the player walks in, the fog changes slowly and the zone's sound gets louder.
// Created by Isac Artzi

using UnityEngine;

public class Zone : MonoBehaviour
{
    public string zoneName = "Forest";

    [Header("How big is the zone? (meters)")]
    public Vector2 size = new Vector2(14f, 14f);

    [Header("Mood")]
    public Color fogColor = new Color(0.6f, 0.75f, 0.65f);
    [Range(0f, 0.2f)] public float fogAmount = 0.02f;

    [Header("Sound (Topic 6)")]
    public AudioSource zoneSound;
    [Range(0f, 1f)] public float soundVolume = 0.6f;

    [Tooltip("How many seconds a change takes. Slow changes feel natural.")]
    public float changeSeconds = 2f;

    public bool PlayerInside
    {
        get
        {
            Vector3 p = transform.InverseTransformPoint(Player.Position);
            return Mathf.Abs(p.x) <= size.x / 2f && Mathf.Abs(p.z) <= size.y / 2f;
        }
    }

    void Start()
    {
        if (zoneSound != null)
        {
            zoneSound.volume = 0f;
            zoneSound.loop = true;
            zoneSound.Play();
        }
    }

    void Update()
    {
        float part = Time.deltaTime / Mathf.Max(0.1f, changeSeconds);
        bool inside = PlayerInside;

        if (inside)
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, fogColor, part);
            RenderSettings.fogDensity = Mathf.Lerp(RenderSettings.fogDensity, fogAmount, part);
        }
        if (zoneSound != null)
            zoneSound.volume = Mathf.MoveTowards(zoneSound.volume, inside ? soundVolume : 0f, part * soundVolume);
    }

    // Draws the edge of the zone in the Scene window. Players never see it.
    void OnDrawGizmos()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = fogColor;
        Gizmos.DrawWireCube(Vector3.up, new Vector3(size.x, 2f, size.y));
    }
}
