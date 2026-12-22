# Activity 3.4: Make It Fast

Week 6, Thursday · about 65 minutes · headset

### ▶ [Open the version with check boxes](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/introduction-to-vr/activities/activity-3-4.html)

**Why we do this.** Your world is full now, and it may be slow. You use four tools that professionals use, and you prove with numbers that they work.

**It helps with:** *Environment Creation*. It asks for a comparison **before and after**, with **three objects**. That is exactly today's table.

**You will make:** a before and after table with three objects.

**Save a copy first:** *File > Save As*, name `ElariaGame_backup`. Then open `ElariaGame` again.

## Part A. Measure before (10 min)

1. Choose three things in your world, for example *trees*, *rocks* and *walls*.
2. Build and run. For each one, stand where you see many of them. Write down the average FPS.
3. Type the numbers into the [Speed Table](https://isac-artzi.github.io/Resources-for-Game-Development-Courses/introduction-to-vr/tools/speed-table.html).

## Part B. Hide what is far away: LOD (10 min)

LOD means *level of detail*. Far things can be simpler, or can disappear.

1. Select the group *Tree copies*.
2. Choose **Elaria Kit > Topic 3 > Hide When Far Away (LOD)**.
3. In the Scene window, move away from a tree until it disappears. If you notice it, click the tree and make the number in **LOD Group** smaller.

## Part C. Do not draw what is behind a wall: occlusion culling (15 min)

1. Select all walls and big rocks. At the top right of the Inspector, open the small arrow next to **Static** and choose **Everything**.
2. Choose **Window > Rendering > Occlusion Culling**. Open the **Bake** tab and click **Bake**.
3. Never do this for things that move: the door, the artifact pieces, the belt.

## Part D. Paint the light once: lightmapping (15 min)

1. Click **Directional Light**. Set **Mode** to **Baked**.
2. Choose **Window > Rendering > Lighting**. If there is no Lighting Settings file, click **New Lighting Settings**.
3. Set **Lightmap Resolution** to 10. Small numbers are fast.
4. Click **Generate Lighting**. Wait. Get a coffee.

## Part E. Measure after (15 min)

1. Build and run. Stand in the **same three places**. Write down the new numbers.
2. Press **Copy the results** in the Speed Table and paste them into your Game Design Document.
3. Write one sentence for each object: *"We changed ... because ..., and the speed went from ... to ..."*

## You are done when

- Your table with three objects is in the **POST** column.
- You wrote which tool helped the most.

## If something goes wrong

| Problem | Try this |
|---|---|
| Before and after are both 72 | The Quest never shows more than its limit. Test with more trees, or say in your report that you had time to spare. |
| Walls disappear when I look at them | Bake occlusion again after you move walls. |
| Baking the light takes forever | Set Lightmap Resolution to 5, or set only the walls to Static. |
| Black spots on a model | Click the model file, open *Model*, check **Generate Lightmap UVs**, click *Apply*, bake again. |

---

Created by Isac Artzi
