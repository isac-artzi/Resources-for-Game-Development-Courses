# Activity 4.3: Draw Less, Show More

Week 9 · Wednesday · about 60 minutes

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-4-3.html)

**Why we do this.** The best way to be fast is not to draw things that nobody sees, and to draw many equal things together.

**It helps with:** *Rendering Engine*, Part 2, step 4: find a problem with a profiler, then use LOD, occlusion culling or instancing.

**You will make:** a table with numbers from before and after one optimization.

## Part A. Make it slow (15 min)
1. Fill the scene with 3000 copies of one mesh, each as its own object.

<details><summary><b>Unity</b></summary>

1. Make a material and check **Enable GPU Instancing** (Inspector, near the bottom).
2. Make an empty GameObject with this script. Choose the mesh **Sphere** and your material. Leave **Use Instancing** off.

→ [`Unity/Crowd.cs`](./Unity/Crowd.cs)

</details>

<details><summary><b>Unreal</b></summary>

1. Make an Actor Blueprint `BP_Crowd`. Add a variable `Count` = 3000.
2. **Event BeginPlay** → **For Loop** (0 to `Count` − 1) → **Add Static Mesh Component** (choose a Sphere). For the location: X = (Index **%** 55) × 150, Y = (Index / 55) × 150.

</details>

<details><summary><b>Godot</b></summary>

Add a **Node3D** with this script. In **Mesh**, choose **New SphereMesh**. Leave **Use Multimesh** off.

→ [`Godot/crowd.gd`](./Godot/crowd.gd)

</details>


2. Measure from **one fixed place** of the camera, and write the numbers into the table.

| | ms per frame | Draw calls or batches | Triangles |
|---|---|---|---|
| Before | | | |
| After instancing | | | |
| After our own choice | | | |

<details><summary><b>Unity</b></summary>

Click **Stats** in the Game view. You see *Batches* and *Tris*. More detail: **Window > Analysis > Profiler**.

</details>

<details><summary><b>Unreal</b></summary>

In the console: `stat unit` for ms, `stat rhi` for *DrawPrimitive calls* and *Triangles drawn*.

</details>

<details><summary><b>Godot</b></summary>

**Debugger > Monitors > Raster**: *Total Draw Calls* and *Total Primitives*. For ms, use the frame meter from [Activity 3.3](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-3-3.html).

</details>

## Part B. Instancing (15 min)
1. Now draw the same 3000 copies together.

<details><summary><b>Unity</b></summary>

Stop the game, check **Use Instancing** in the script, and play again.

</details>

<details><summary><b>Unreal</b></summary>

Make a copy, `BP_CrowdFast`. Add one **Instanced Static Mesh** component with the same sphere. In the loop, use **Add Instance** instead of *Add Static Mesh Component*.

</details>

<details><summary><b>Godot</b></summary>

Stop the game, check **Use Multimesh** in the script, and play again.

</details>


2. Which number changes most? Which number does **not** change? Why?
## Part C. Your own choice (20 min)
1. Choose **one** more technique and try it on something in your scene.

<details><summary><b>Unity</b></summary>

- **LOD:** select an imported model, then in the Inspector look for **Mesh LOD > Generate Mesh LODs**, or add a **LOD Group** by hand.
- **Occlusion culling:** mark big walls as **Static**, open **Window > Rendering > Occlusion Culling**, and press **Bake**.

</details>

<details><summary><b>Unreal</b></summary>

- **LOD:** open a Static Mesh. In **LOD Settings**, set **Number of LODs** to 4 and click **Apply Changes**. Switch off Nanite for this mesh first.
- **Nanite:** right-click a detailed mesh and choose **Nanite > Enable**. It chooses the details by itself.
- **Occlusion culling** is always on. Hide 3000 spheres behind a wall and look at the numbers. Type `freezerendering`, and fly around to see what was not drawn.

</details>

<details><summary><b>Godot</b></summary>

- **LOD:** Godot makes LODs when it imports a `.glb` model. Go far away and look at the number of primitives.
- **Occlusion culling:** switch on **Project Settings > Rendering > Occlusion Culling > Use Occlusion Culling**. Add an **OccluderInstance3D** and click **Bake Occluders**.

</details>


2. Measure again from the same place.
## Part D. Say what you found (10 min)
1. Explain one number to another team: *It went from ... to ..., because ...*
## You are done when
- Your table has three rows of your own numbers.
- Your **POST** has the table, two screenshots and one sentence.
## If something goes wrong
| Problem | Try this |
|---|---|
| Unity: an error about instancing | Check **Enable GPU Instancing** on the material. |
| Before and after are the same in ms | Your computer is strong. Use 20,000 copies. Also switch off V-Sync ([Activity 3.3](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-3-3.html) shows how). |
| The number of triangles does not change | Correct! Instancing saves draw calls, not triangles. LOD saves triangles. |
| Everything freezes | Too many copies. Stop, and start with 1000. |

---

Created by Isac Artzi
