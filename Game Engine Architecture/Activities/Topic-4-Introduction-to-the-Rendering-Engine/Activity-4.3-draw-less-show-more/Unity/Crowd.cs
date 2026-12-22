// Crowd.cs
// Put this on an empty GameObject. Drag a mesh and a material into the slots.
// It draws many copies of one mesh in two different ways, so you can compare.
using System.Collections.Generic;
using UnityEngine;

public class Crowd : MonoBehaviour
{
    public Mesh mesh;                       // for example: Sphere
    public Material material;               // must have "Enable GPU Instancing" checked
    public int count = 3000;
    public bool useInstancing = false;      // choose BEFORE you press Play

    readonly List<Matrix4x4[]> groups = new List<Matrix4x4[]>();

    void Start()
    {
        int side = Mathf.CeilToInt(Mathf.Sqrt(count));
        List<Matrix4x4> all = new List<Matrix4x4>();
        for (int i = 0; i < count; i++)
        {
            Vector3 p = transform.position + new Vector3(i % side, 0, i / side) * 1.5f;
            if (useInstancing) all.Add(Matrix4x4.Translate(p));
            else MakeObject(p);
        }
        // One call can draw 1000 copies here, so we make groups.
        for (int i = 0; i < all.Count; i += 1000)
            groups.Add(all.GetRange(i, Mathf.Min(1000, all.Count - i)).ToArray());
    }

    void MakeObject(Vector3 p)              // way 1: one GameObject for every copy
    {
        GameObject g = new GameObject("Copy");
        g.transform.position = p;
        g.AddComponent<MeshFilter>().sharedMesh = mesh;
        g.AddComponent<MeshRenderer>().sharedMaterial = material;
    }

    void Update()                           // way 2: "draw this mesh 1000 times"
    {
        foreach (Matrix4x4[] g in groups)
            Graphics.RenderMeshInstanced(new RenderParams(material), mesh, 0, g);
    }
}
