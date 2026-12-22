# Activity 4.1: Build a Small World

Week 8 · Wednesday · about 55 minutes

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/game-engine-architecture/activities/activity-4-1.html)

**Why we do this.** Before you can make light and materials beautiful, you need something to look at. A small, tidy scene is enough.

**It helps with:** *Rendering Engine*, Part 2, steps 1 and 2: five shapes, one import and one texture.

**You will make:** a 3D scene with five different shapes, one model from the internet and one texture.

## Part A. Plan (5 min)
1. Choose a theme: a room, a camp, a temple, a space station. Draw it from above in two minutes.
## Part B. Five shapes (20 min)
1. Follow the steps for your engine.

<details><summary><b>Unity</b></summary>

1. Create a **Universal 3D** project called *RenderLab*.
2. Use **GameObject > 3D Object** to add a Plane, Cube, Sphere, Cylinder and Capsule.
3. Learn three keys: **W** move, **E** rotate, **R** scale. The key **F** shows the selected object.
4. Hold **Ctrl** (Mac: **Cmd**) while you move something. It snaps to the grid.

</details>

<details><summary><b>Unreal</b></summary>

1. Create a project: **Games > Blank**, called *RenderLab*. Choose **File > New Level > Basic**. It has a floor, a sun and a sky.
2. Open **Window > Place Actors > Shapes** and add a Cube, Sphere, Cylinder, Cone and Plane.
3. Learn three keys: **W** move, **E** rotate, **R** scale. The key **F** shows the selected object.
4. Snapping to the grid is in the top right corner of the viewport.

</details>

<details><summary><b>Godot</b></summary>

1. Create a project called *RenderLab*. Use the renderer **Forward+** if your laptop can. Click **3D Scene**.
2. Add five **MeshInstance3D** nodes. Choose a different mesh for each: Plane, Box, Sphere, Cylinder, Capsule.
3. Learn three keys: **W** move, **E** rotate, **R** scale. The key **F** shows the selected node.
4. Add a **Camera3D**, and a sun and sky: click the three dots in the toolbar and choose **Add Sun to Scene** and **Add Environment to Scene**.

</details>


2. Give every object a good name: *Wall_Left*, not *Cube (3)*.
## Part C. One model (15 min)
1. Get a free model: [Kenney](https://kenney.nl/assets/category:3D), [Poly Haven](https://polyhaven.com/models) or [Quaternius](https://quaternius.com). Write down the name and the license.
2. Bring it into your engine:

<details><summary><b>Unity</b></summary>

Drag an `.fbx` file into the Project window, then into the scene.

</details>

<details><summary><b>Unreal</b></summary>

Drag an `.fbx` or `.glb` file into the Content Browser. Accept the import settings. Or get a free asset from **Fab** (**Window > Fab**).

</details>

<details><summary><b>Godot</b></summary>

Drag a `.glb` file into the FileSystem panel, then into the scene.

</details>

## Part D. One texture (10 min)
1. Get a seamless texture, for example wood or stone, from [ambientcg.com](https://ambientcg.com). The 1K version is enough.
2. Put it on the floor.

<details><summary><b>Unity</b></summary>

Right-click in the Project window: **Create > Material**. Drag the texture onto the small square next to **Base Map**. Change **Tiling** to 5, 5. Drag the material onto the floor.

</details>

<details><summary><b>Unreal</b></summary>

Drag the texture into the Content Browser. Right-click it and choose **Create Material**. Drag the material onto the floor.

</details>

<details><summary><b>Godot</b></summary>

Select the floor. In **Surface Material Override**, choose **New StandardMaterial3D**. Put the texture into **Albedo > Texture**. Change **UV1 > Scale** to 5, 5, 5.

</details>

## Part E. Save (5 min)
1. Save the scene. Push it to GitHub. You need it in the next three classes.
## You are done when
- Your scene has five different shapes, one model and one texture.
- Your **POST** has a screenshot, and the names and licenses of the things you downloaded.
## If something goes wrong
| Problem | Try this |
|---|---|
| The model is huge or tiny | Change the scale in the import settings (Unity, Unreal) or on the node (Godot). |
| The model is pink (Unity) | Its material is for another pipeline. Make a new **URP > Lit** material. |
| I cannot find the model | Select it in the list, move the mouse over the scene, and press **F**. |
| The texture is stretched | Change the tiling or UV scale. |

---

Created by Isac Artzi
