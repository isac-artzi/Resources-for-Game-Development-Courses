# Activity 3.1: Plant the Forest

Week 5, Tuesday · about 60 minutes · paper, then laptop

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/introduction-to-vr/activities/activity-3-1.html)

**Why we do this.** You turn an empty floor into a place. You learn how to find free 3D models, bring them into Unity, and give them the right size.

**It helps with:** *Environment Creation*. It asks for sketches, models and textures for your three zones.

**You will make:** a sketch of the forest, and a forest with at least two kinds of plants.

## Part A. Sketch first (15 min)

1. Draw your forest from above. Show the path, the artifact piece, the guide, and one thing that people will remember.
2. Write three words for the feeling, for example *quiet, green, old*.
3. Write one sentence: *"We chose this because ..."* You need it for your document.
4. Take a photo of the sketch.

## Part B. Get free models (15 min)

1. Open one of these sites. All have simple models that are good for VR:
    - [Kenney: Nature Kit](https://kenney.nl/assets/nature-kit)
    - [Quaternius](https://quaternius.com)
    - [Poly Pizza](https://poly.pizza)
2. Download a pack or two or three single models. Choose the format **FBX**.
3. Write down the name, the site and the license of each one. You must give credit in your document.
4. In Unity, make the folder *Assets/Models* and drag your files into it.

**Check:** you can see a small picture of each model in the Project window.

## Part C. The right size (10 min)

1. Drag a tree into the scene and put it in Zone 1.
2. Select it and choose **Elaria Kit > Topic 3 > Measure Selected Object**.
3. A small tree is about 3 to 5 meters high. If yours is 0.3 meters, change its **Scale** to 10.
4. Measure again.

## Part D. Plant many (15 min)

1. Select your tree. Choose **Elaria Kit > Topic 3 > Scatter 10 Copies in This Zone**. The path in the middle stays free.
2. Do the same with a bush, a rock or a mushroom.
3. Move a few by hand. Hide the artifact piece behind something.
4. Press Play and walk through your forest.

**Check:** you can walk from the start to the gate without hitting a tree.

## You are done when

- Your sketch and a screenshot of the same place in Unity are in the **POST** column, next to each other.
- You wrote which site each model came from.

## If something goes wrong

| Problem | Try this |
|---|---|
| The model is pink | Select its material. In the *Shader* box choose *Universal Render Pipeline > Lit*. |
| The model is white | Its picture file is missing. Drag the texture file (often *colormap.png*) onto it. |
| The trees lie on their side | Set Rotation X to -90 or 0 on the first tree, delete the copies, and scatter again. |
| *Drag the model into the scene first* | You selected the file in the Project window. Select the tree in the Hierarchy. |

---

Created by Isac Artzi
