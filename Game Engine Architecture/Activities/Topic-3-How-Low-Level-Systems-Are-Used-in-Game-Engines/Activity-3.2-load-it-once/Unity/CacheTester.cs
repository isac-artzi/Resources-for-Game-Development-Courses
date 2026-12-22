// CacheTester.cs
// Put this on another empty GameObject called "Tester".
// Type the names of YOUR textures in the Inspector, without .png or .jpg
using UnityEngine;
using UnityEngine.InputSystem;

public class CacheTester : MonoBehaviour
{
    public string[] textureNames;

    void Update()
    {
        Keyboard k = Keyboard.current;
        if (k == null) return;

        if (k.lKey.wasPressedThisFrame)                 // L = load everything
            foreach (string n in textureNames) TextureCache.Instance.Get(n);

        if (k.cKey.wasPressedThisFrame)                 // C = clear the cache
            TextureCache.Instance.ClearAll();
    }

    void OnGUI()
    {
        TextureCache c = TextureCache.Instance;
        GUI.skin.label.fontSize = 24;
        GUI.Label(new Rect(20, 20, 600, 160),
            "L = load all   C = clear" +
            "\nLoads from disk: " + c.loads +
            "\nCache hits: " + c.hits +
            "\nTexture memory: " + c.MemoryInMB().ToString("F1") + " MB");
    }
}
