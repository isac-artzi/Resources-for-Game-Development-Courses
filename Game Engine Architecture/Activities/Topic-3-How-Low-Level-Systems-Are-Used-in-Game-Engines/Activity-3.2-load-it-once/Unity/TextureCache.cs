// TextureCache.cs
// Put this on ONE empty GameObject called "Cache".
// It loads a texture the first time. After that it gives you the same one again.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;

public class TextureCache : MonoBehaviour
{
    public static TextureCache Instance;

    readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();
    public int loads = 0;       // came from the disk
    public int hits = 0;        // was already in memory

    void Awake() { Instance = this; }

    public Texture2D Get(string textureName)
    {
        // 1. Do we have it already?
        if (cache.TryGetValue(textureName, out Texture2D found))
        {
            hits++;
            return found;
        }

        // 2. No. Load it from the folder Assets/Resources
        Texture2D loaded = Resources.Load<Texture2D>(textureName);
        if (loaded == null)
        {
            // Help: show the names that Unity CAN find.
            string names = "";
            foreach (Texture2D t in Resources.LoadAll<Texture2D>("")) names += t.name + "  ";
            Debug.LogError("I cannot find '" + textureName + "'. In Assets/Resources I see: " + names);
            return null;
        }

        // 3. Remember it for next time.
        loads++;
        cache[textureName] = loaded;
        return loaded;
    }

    public void ClearAll()
    {
        foreach (Texture2D t in cache.Values) Resources.UnloadAsset(t);
        cache.Clear();
    }

    // The real size in memory, measured by Unity (works in the editor).
    public float MemoryInMB()
    {
        long bytes = 0;
        foreach (Texture2D t in cache.Values) bytes += Profiler.GetRuntimeMemorySizeLong(t);
        return bytes / 1024f / 1024f;
    }
}
